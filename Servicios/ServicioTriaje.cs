using NeuroHealthDesktop.Dominio;
using NeuroHealthDesktop.Interfaces;
using NeuroHealthDesktop.Enums;

namespace NeuroHealthDesktop.Servicios
{
    public class ServicioTriaje : IServicioTriaje
    {
        public NivelUrgencia Clasificar(SignosVitales signos)
        {
            if (EsRojo(signos)) return NivelUrgencia.Rojo;
            if (EsAmarillo(signos)) return NivelUrgencia.Amarillo;
            return NivelUrgencia.Verde;
        }

        private bool EsRojo(SignosVitales signos)
        {
            int sistolica = 0;

            if (!string.IsNullOrEmpty(signos.Presion))
            {
                string[] partesPresion = signos.Presion.Split('/');
                int.TryParse(partesPresion[0], out sistolica);
            }

            return signos.Saturacion < 90 ||
                   signos.Dolor >= 9 ||
                   signos.Pulso > 150 ||
                   signos.Pulso < 40 ||
                   signos.Temperatura > 40 ||
                   sistolica >= 180;
        }

        private bool EsAmarillo(SignosVitales signos)
        {
            return (signos.Dolor >= 5 && signos.Dolor < 9) ||
                   (signos.Temperatura >= 38 && signos.Temperatura <= 40) ||
                   (signos.Saturacion >= 90 && signos.Saturacion < 95);
        }
    }
}
