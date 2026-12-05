using System;

namespace Dominio
{
    public class EvidenciaFisica : Evidencia
    {
        public string Tipo { get; set; }
        public bool Huella { get; set; } 

        public EvidenciaFisica(int id, string descripcion, DateTime fechaRecoleccion, string tipo, bool huella)
            : base(id, descripcion, fechaRecoleccion)
        {
            Tipo = tipo;
            Huella = huella;
        }

        public EvidenciaFisica() : base()
        {
        }

        public override string ToString()
        {
            return base.ToString() + $"-Tipo: {Tipo}";
        }

        public override int calcularPeso()
        {
            int punto = base.calcularPeso();

            if (Huella == true) 
            {
                punto += 40;
            }

            return punto;
        }
    }
}