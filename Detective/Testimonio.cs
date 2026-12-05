using System;

namespace Dominio
{
    public class Testimonio : Evidencia
    {
        public string NombreTestigo { get; set; }
        public string Credibilidad { get; set; } 

        public Testimonio(int id, string descripcion, DateTime fechaRecoleccion, string nombreTestigo, string credibilidad)
            : base(id, descripcion, fechaRecoleccion)
        {
            NombreTestigo = nombreTestigo;
            Credibilidad = credibilidad;
        }

        public Testimonio() : base()
        {
        }

        public override string ToString()
        {
            return base.ToString() + $"-Testigo: {NombreTestigo}-Credibilidad: {Credibilidad}";
        }

        public override int calcularPeso()
        {
            int punto = base.calcularPeso();

            if (Credibilidad == "Medio" || Credibilidad == "Alto")
            {
                punto += 10;
            }

            return punto;
        }
    }
}