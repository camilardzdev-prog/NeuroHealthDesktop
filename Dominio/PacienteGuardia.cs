using System;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Dominio
{
    public class PacienteGuardia : Paciente
    {
        public override TipoPaciente Tipo => TipoPaciente.Guardia;
        public PacienteGuardia(long dni, string nombre, int edad, MotivoConsulta motivo, SignosVitales signos)
            : base(dni, nombre, edad, motivo, signos)
        {
            RequiereCamilla = false;
        }

        public PacienteGuardia(long dni, string nombre, MotivoConsulta motivo)
            : base(dni, nombre, 0, motivo, new SignosVitales())
        {
            RequiereCamilla = false;
        }

        public PacienteGuardia(long dni, string nombre, int edad, MotivoConsulta motivo, SignosVitales signos, DateTime fecha, NivelUrgencia nivel, bool requiereCamilla)
            : base(dni, nombre, edad, motivo, signos, fecha, nivel)
        {
            RequiereCamilla = requiereCamilla;
        }

        public PacienteGuardia() : base()
        {
            RequiereCamilla = false;
        }

        public override string ObtenerDescripcion()
        {
            bool variable = RequiereCamilla ?? false;
            return base.ObtenerDescripcion() + (variable ? " | Requiere camilla" : " | No requiere camilla");
        }
    }
}
