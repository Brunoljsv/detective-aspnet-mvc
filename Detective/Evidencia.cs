using System;

namespace Dominio
{
    public abstract class Evidencia
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaRecoleccion { get; set; }

        public Evidencia(int id, string descripcion, DateTime fechaRecoleccion)
        {
            Id = id;
            Descripcion = descripcion;
            FechaRecoleccion = fechaRecoleccion;
        }

        public Evidencia()
        {
        }

        public override string ToString()
        {
            return $"{Id}-{FechaRecoleccion.ToShortDateString()}-{Descripcion}";
        }

        public virtual int calcularPeso()
        {
            int punto = 0;

           
            if (FechaRecoleccion >= DateTime.Now.AddMonths(-6))
            {
                punto += 5;
            }
            else
            {
                punto += 3;
            }

            return punto;
        }
    }
}