using System;
using System.Collections.Generic;
using System.Linq;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Interfaces;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Servicios
{
    public class ServicioPacientes
    {
        private readonly List<Paciente> colaEspera;
        private readonly List<Paciente> pacientesAdmitidos;
        private readonly IRepositorioPacientes _repositorioPacientes;
        private readonly IServicioTriaje _servicioTriaje;

        public ServicioPacientes(IRepositorioPacientes repositorioPacientes, IServicioTriaje servicioTriaje)
        {
            _repositorioPacientes = repositorioPacientes ?? throw new ArgumentNullException(nameof(repositorioPacientes));
            _servicioTriaje = servicioTriaje ?? throw new ArgumentNullException(nameof(servicioTriaje));

            colaEspera = new List<Paciente>();
            pacientesAdmitidos = new List<Paciente>();

            CargarDatosIniciales();
        }

        public List<Paciente> ObtenerEnEspera()
        {
            return colaEspera.ToList();
        }

        public List<Paciente> ObtenerAdmitidos()
        {
            return pacientesAdmitidos.OrderByDescending(p => p.FechaIngreso).ToList();
        }

        private void CargarDatosIniciales()
        {
            var todos = _repositorioPacientes.ObtenerTodos();
            colaEspera.Clear();
            pacientesAdmitidos.Clear();
            foreach (var p in todos)
            {
                if (p.NivelUrgencia == NivelUrgencia.SinEvaluar)
                    colaEspera.Add(p);
                else
                    pacientesAdmitidos.Add(p);
            }
        }

        public Paciente? ObtenerPorDni(long dni)
        {
            var paciente = pacientesAdmitidos.FirstOrDefault(p => p.Dni == dni)
                           ?? colaEspera.FirstOrDefault(p => p.Dni == dni);

            if (paciente == null)
            {
                paciente = _repositorioPacientes.BuscarPorDni(dni);
            }

            return paciente;
        }

        public ResultadoOperacion<Paciente> RegistrarPaciente(Paciente paciente)
        {
            if (paciente.Dni is < 10000000 or > 99999999 || string.IsNullOrWhiteSpace(paciente.Nombre)
                || paciente.Nombre.Length > 120 || paciente.Edad is < 1 or > 120
                || paciente.NivelUrgencia != NivelUrgencia.SinEvaluar)
                return ResultadoOperacion<Paciente>.Error("Revisá el DNI de ocho cifras, el nombre y la edad.");
            if (paciente is PacientePediatrico && (string.IsNullOrWhiteSpace(paciente.AdultoResponsable)
                || paciente.AdultoResponsable.Length > 120))
                return ResultadoOperacion<Paciente>.Error("Ingresá un adulto responsable.");
            var signos = paciente.Signos;
            if (signos.Pulso is < 1 or > 250 || signos.Temperatura is <= 0 or > 50
                || signos.Saturacion is < 1 or > 100 || signos.Dolor is < 0 or > 10
                || !System.Text.RegularExpressions.Regex.IsMatch(signos.Presion, @"\A[1-9][0-9]{0,2}/[1-9][0-9]{0,2}\z"))
                return ResultadoOperacion<Paciente>.Error("Completá los signos. Usá el formato 120/80 para la presión.");

            if (pacientesAdmitidos.Any(p => p.Dni == paciente.Dni) ||
                colaEspera.Any(p => p.Dni == paciente.Dni) ||
                _repositorioPacientes.ExisteDni(paciente.Dni))
            {
                return ResultadoOperacion<Paciente>.Error("El paciente ya existe en el sistema.");
            }

            _repositorioPacientes.Agregar(paciente);
            colaEspera.Add(paciente);
            return ResultadoOperacion<Paciente>.Correcto("Paciente registrado con éxito.", paciente);
        }

        public ResultadoOperacion<Paciente> EvaluarPaciente(long dni)
        {
            var paciente = colaEspera.SingleOrDefault(p => p.Dni == dni);
            if (paciente == null)
                return ResultadoOperacion<Paciente>.Error("El registro ya no está en espera.");

            var nivel = _servicioTriaje.Clasificar(paciente.Signos);
            if (!_repositorioPacientes.IntentarAdmitir(dni, nivel))
                return ResultadoOperacion<Paciente>.Error("El registro cambió. Actualizá el listado.");

            paciente.NivelUrgencia = nivel;
            colaEspera.Remove(paciente);
            pacientesAdmitidos.Add(paciente);
            return ResultadoOperacion<Paciente>.Correcto("Evaluación guardada.", paciente);
        }

        public void RecargarDesdeBaseDeDatos() => CargarDatosIniciales();

        public double CalcularEdadPromedioAdmitidos() =>
            pacientesAdmitidos.Any() ? pacientesAdmitidos.Average(p => p.Edad) : 0;

        public double CalcularPorcentajeCriticos()
        {
            if (!pacientesAdmitidos.Any()) return 0;
            return (double)pacientesAdmitidos.Count(p => p.NivelUrgencia == NivelUrgencia.Rojo) / pacientesAdmitidos.Count * 100;
        }

        public int ContarAdmitidos() => pacientesAdmitidos.Count;
        public int ContarEnEspera() => colaEspera.Count;
        public int ContarPorNivel(NivelUrgencia nivel) => pacientesAdmitidos.Count(p => p.NivelUrgencia == nivel);
    }
}
