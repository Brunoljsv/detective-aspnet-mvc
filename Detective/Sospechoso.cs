using System;

namespace Dominio
{
    public class Sospechoso
    {
        private string _nombre;
        private string _cedula;
        private DateTime _fechaNacimiento;
        private bool _antecedente;


        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool Antecedente { get; set; }


        public Sospechoso(string nombre, string cedula, DateTime fechaNacimiento, bool antecedente)
        {
            _nombre = nombre;
            _cedula = cedula;
            _fechaNacimiento = fechaNacimiento;
            _antecedente = antecedente;

            Nombre = nombre;
            Cedula = cedula;
            FechaNacimiento = fechaNacimiento;
            Antecedente = antecedente;
        }

        public Sospechoso()
        {
        }

        public void Valida()
        {
            if (string.IsNullOrEmpty(Nombre))
            {
                throw new Exception("El nombre no puede ser vacío");
            }
        }

        public override bool Equals(object obj)
        {
            return obj is Sospechoso s && Cedula == s.Cedula;
        }

        public override int GetHashCode()
        {
            return Cedula == null ? 0 : Cedula.GetHashCode();
        }
   
 
public int CalcularEdad()
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;

            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }

            return edad;
        }
    }
}

