using System;
using System.Collections.Generic;

namespace Dominio
{
    public class Caso
    {
        private int _id;
        private string _nombre;
        private string _descripcion;
        private bool _estado;
        private Sospechoso _sospechoso;
        private Investigador _investigador;
        private List<Evidencia> _evidencias;

        public int Id { get { return _id; } set { _id = value; } }
        public string Nombre { get { return _nombre; } set { _nombre = value; } }
        public string Descripcion { get { return _descripcion; } set { _descripcion = value; } }
        public bool Estado { get { return _estado; } set { _estado = value; } }
        public Sospechoso Sospechoso { get { return _sospechoso; } set { _sospechoso = value; } }
        public Investigador Investigador { get { return _investigador; } set { _investigador = value; } }
        public List<Evidencia> Evidencias { get { return _evidencias; } set { _evidencias = value; } }

        public Caso(int id, string nombre, string descripcion, bool estado, Sospechoso sospechoso, Investigador investigador, List<Evidencia> evidencias)
        {
            _id = id;
            _nombre = nombre;
            _descripcion = descripcion;
            _estado = estado;
            _sospechoso = sospechoso;
            _investigador = investigador;
            _evidencias = evidencias ?? new List<Evidencia>();
        }

        public Caso()
        {
            _evidencias = new List<Evidencia>();
        }

       
        public int CalcularPesoTotal()
        {
            int total = 0;

            if (_evidencias != null)
            {
                foreach (Evidencia e in _evidencias)
                {
                    total += e.calcularPeso(); 
                }
            }

            

            return total;
        }
    
        // Calcula la recomendacion a partir de las evidencias y los antecedentes.
        public string ObtenerRecomendacion()
        {
            int peso = CalcularPesoTotal();
            if (Sospechoso != null && Sospechoso.Antecedente)
            {
                peso += 10;
            }
            if (peso > 100)
            {
                peso = 100;
            }
            if (peso < 30)
            {
                return "Desestimado - No se recomienda imputar";
            }
            if (peso <= 70)
            {
                return "Continuar investigando - No se recomienda imputar por ahora";
            }
            return "Imputacion inminente - Se recomienda imputar";
        }

        public void validar()
        {
            if (string.IsNullOrEmpty(_nombre))throw new Exception ("el nombre no puede ser vacio") ;
            if (string.IsNullOrEmpty(_descripcion)) throw new Exception("no puede ser vacio");
        }
    }

}

