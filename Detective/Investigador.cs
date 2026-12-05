namespace Dominio
{
 

    public class Investigador
    {
        
        private string _mail;
        private string _contrasenia;
        private string _nombre;
        private RolInvestigador _rol;

        public string Mail { get { return _mail; } set { _mail = value; } }
        public string Contrasenia { get { return _contrasenia; } set { _contrasenia = value; } }
        public string Nombre { get { return _nombre; } set { _nombre = value; } }
        public RolInvestigador Rol { get { return _rol; } set { _rol = value; } }

       
        public Investigador() { }

        public Investigador(string mail, string contrasenia, string nombre, RolInvestigador rol)
        {
            _mail = mail;
            _contrasenia = contrasenia;
            _nombre = nombre;
            _rol = rol;
        }
      
        }
    }


