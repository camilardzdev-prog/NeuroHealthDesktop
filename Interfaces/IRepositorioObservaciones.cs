using System.Collections.Generic;
using NeuroHealthDesktop.Dominio;

namespace NeuroHealthDesktop.Interfaces
{
    public interface IRepositorioObservaciones
    {
        void Agregar(Observacion observacion);
        List<Observacion> ObtenerTodas();
        List<Observacion> ObtenerPorDniPaciente(long dniPaciente);
    }
}
