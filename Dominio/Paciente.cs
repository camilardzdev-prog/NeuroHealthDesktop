using System;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Dominio
{
    public abstract class Paciente
    {
        public long Dni { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }
        public NivelUrgencia NivelUrgencia { get; set; }
        public DateTime FechaIngreso { get; set; }
        public bool? RequiereCamilla { get; set; }
        public string? AdultoResponsable { get; set; }
        public MotivoConsulta Motivo { get; set; }
        public SignosVitales Signos { get; set; }
        public abstract TipoPaciente Tipo { get; }
        public string MotivoDescripcion => Motivo.ToString();
        public string NivelUrgenciaTexto => NivelUrgencia.ToString();
        public decimal TemperaturaPaciente => Signos?.Temperatura ?? 0.0m;
        public string PresionPaciente => Signos?.Presion ?? "Sin registrar";
        public int PulsoPaciente => Signos?.Pulso ?? 0;
        public int SaturacionPaciente => Signos?.Saturacion ?? 0;
        public int DolorPaciente => Signos?.Dolor ?? 0;

        protected Paciente(long dni, string nombre, int edad, MotivoConsulta motivo, SignosVitales signos)
        {
            Dni = dni;
            Nombre = nombre;
            Edad = edad;
            Motivo = motivo;
            Signos = signos ?? new SignosVitales();
            FechaIngreso = DateTime.Now;
            NivelUrgencia = NivelUrgencia.SinEvaluar;
        }

        protected Paciente(long dni, string nombre, int edad, MotivoConsulta motivo, SignosVitales signos, DateTime fechaIngreso, NivelUrgencia nivel)
        {
            Dni = dni;
            Nombre = nombre;
            Edad = edad;
            Motivo = motivo;
            Signos = signos ?? new SignosVitales();
            FechaIngreso = fechaIngreso;
            NivelUrgencia = nivel;
        }

        protected Paciente()
        {
            Motivo = MotivoConsulta.Otro;
            Signos = new SignosVitales();
            FechaIngreso = DateTime.Now;
            NivelUrgencia = NivelUrgencia.SinEvaluar;
        }

        public virtual string ObtenerDescripcion()
        {
            return $"DNI: {Dni} - {Nombre} ({Edad} años) | Urgencia: {NivelUrgenciaTexto}";
        }

        public override string ToString() => $"{Nombre} (DNI: {Dni})";
    }
}
