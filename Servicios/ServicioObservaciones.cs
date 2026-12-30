using System;
using System.Collections.Generic;
using System.Linq;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Interfaces;

namespace NeuroHealthDesktop.Servicios
{
    public class ServicioObservaciones
    {
        private IRepositorioObservaciones repositorioObservaciones;
        private IRepositorioPacientes repositorioPacientes;
        public ServicioObservaciones(IRepositorioObservaciones repositorioObservaciones, IRepositorioPacientes repositorioPacientes)
        {
            this.repositorioObservaciones = repositorioObservaciones;
            this.repositorioPacientes = repositorioPacientes;
        }

        public ResultadoOperacion<Observacion> AgregarObservacion(long dniPaciente, string texto)
        {
            if (texto?.Length > 2000) return ResultadoOperacion<Observacion>.Error("Máximo 2000 caracteres.");
            if (string.IsNullOrWhiteSpace(texto))
                return ResultadoOperacion<Observacion>.Error("La observación no puede estar vacía.");

            var paciente = repositorioPacientes.BuscarPorDni(dniPaciente);

            if (paciente == null)
                return ResultadoOperacion<Observacion>.Error("No se encontró un paciente con ese DNI.");

            Observacion nuevaObservacion = new Observacion
            {
                DniPaciente = dniPaciente,
                Texto = texto,
                Fecha = DateTime.Now
            };

            repositorioObservaciones.Agregar(nuevaObservacion);

            return ResultadoOperacion<Observacion>.Correcto("Observación registrada exitosamente.", nuevaObservacion);
        }

        public List<Observacion> ObtenerObservacionesPorPaciente(long dniPaciente)
        {
            return repositorioObservaciones.ObtenerPorDniPaciente(dniPaciente)
                .OrderByDescending(o => o.Fecha)
                .ToList();
        }

        public List<Observacion> ObtenerTodas()
        {
            return repositorioObservaciones.ObtenerTodas();
        }
    }
}
