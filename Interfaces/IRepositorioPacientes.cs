using System.Collections.Generic;
using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Interfaces
{
    public interface IRepositorioPacientes
    {
        void Agregar(Paciente paciente);
        List<Paciente> ObtenerTodos();
        Paciente? BuscarPorDni(long dni);
        bool ExisteDni(long dni);
        bool IntentarAdmitir(long dni, NivelUrgencia nivel);
        List<Paciente> FiltrarPorNivel(NivelUrgencia nivel);
    }
}
