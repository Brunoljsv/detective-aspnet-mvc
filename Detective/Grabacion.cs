using System;

namespace Dominio
{
    public class Grabacion : Evidencia
    {
        public int Calidad { get; set; }
        public bool EsInfraganti { get; set; }

        public Grabacion(int id, string descripcion, DateTime fechaRecoleccion, int calidad, bool esInfraganti)
            : base(id, descripcion, fechaRecoleccion)
        {
            Calidad = calidad;
            EsInfraganti = esInfraganti;
        }

        public Grabacion() : base()
        {
        }

        public override string ToString()
        {
            return base.ToString() + $"-Calidad: {Calidad}-Infraganti: {EsInfraganti}";
        }

        public override int calcularPeso()
        {
            int punto = base.calcularPeso();

            if (EsInfraganti && Calidad == 3)
            {
                punto += 70;
            }

            return punto;
        }
    }
}