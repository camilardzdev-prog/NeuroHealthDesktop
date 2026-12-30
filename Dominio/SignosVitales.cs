using System;

namespace NeuroHealthDesktop.Dominio
{
    public class SignosVitales
    {
        public int Pulso { get; set; }
        public decimal Temperatura { get; set; }
        public string Presion { get; set; } = string.Empty;
        public int Saturacion { get; set; }
        public int Dolor { get; set; }

        public SignosVitales()
        {
            Presion = "120/80";
        }

        public SignosVitales(int pulso, decimal temperatura, string presion, int saturacion, int dolor)
        {
            Pulso = pulso;
            Temperatura = temperatura;
            Presion = presion;
            Saturacion = saturacion;
            Dolor = dolor;
        }

        public override string ToString()
        {
            return $"Pulso: {Pulso} lpm | Temp: {Temperatura}°C | P.A.: {Presion} | Sat: {Saturacion}% | Dolor: {Dolor}/10";
        }
    }
}
