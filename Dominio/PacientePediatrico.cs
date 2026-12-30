using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Dominio
{
    public class PacientePediatrico : Paciente
    {
        public override TipoPaciente Tipo => TipoPaciente.Pediatrico;

        public PacientePediatrico(long dni, string nombre, int edad, MotivoConsulta motivo, SignosVitales signos, string adulto)
            : base(dni, nombre, edad, motivo, signos)
        {
            AdultoResponsable = adulto;
            RequiereCamilla = null;
        }

        public PacientePediatrico() : base() { }
    }
}
