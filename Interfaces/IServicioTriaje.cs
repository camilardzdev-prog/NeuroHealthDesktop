using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Interfaces
{
    public interface IServicioTriaje
    {
        NivelUrgencia Clasificar(SignosVitales signos);
    }
}
