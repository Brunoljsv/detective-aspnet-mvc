
using Dominio;
using System;
using System.Collections.Generic;

namespace Consola
{
    public class Sistema
    {
        private List<Investigador> _investigadores = new List<Investigador>();
        private List<Sospechoso> _sospechosos = new List<Sospechoso>();
        private List<Caso> _casos = new List<Caso>();
        private int _proximoIdCaso = 1;

        public Sistema()
        {
            CargarDatosDePrueba();
        }

        // CREACION DE DATOS DE PRUEBA
        private void CargarDatosDePrueba()
        {
            // Fiscales
            for (int i = 1; i <= 5; i++)
            {
                _investigadores.Add(new Investigador(
                    $"fiscal{i}@example.com",
                    "1234",
                    $"Fiscal {i}",
                    RolInvestigador.FISCAL));
            }

            // Detectives
            for (int i = 1; i <= 5; i++)
            {
                _investigadores.Add(new Investigador(
                    $"detective{i}@example.com",
                    "1234",
                    $"Detective {i}",
                    RolInvestigador.DETECTIVE));
            }

            // Sospechosos
            for (int i = 1; i <= 15; i++)
            {
                _sospechosos.Add(new Sospechoso(
                    $"Sospechoso {i}",
                    $"500000{i:D2}",
                    new DateTime(1980 + (i % 30), 3, 15),
                    i % 2 == 0));
            }

            // Casos
            for (int i = 1; i <= 10; i++)
            {
                // Asignamos solamente detectives
                Investigador investigadorAsignado =
                    _investigadores[5 + (i - 1) % 5];

                Sospechoso sospechosoAsignado =
                    _sospechosos[(i - 1) % _sospechosos.Count];

                List<Evidencia> listaEvidencias = new List<Evidencia>();

                for (int j = 1; j <= 4; j++)
                {
                    int idEvidencia = (i * 100) + j;
                    string descripcion = $"Evidencia nro {j} del caso {i}";
                    DateTime fecha = DateTime.Now.AddDays(-j);

                    if (j == 1)
                    {
                        listaEvidencias.Add(new EvidenciaFisica(
                            idEvidencia, descripcion, fecha,
                            "Huella dactilar", true));
                    }
                    else if (j == 2)
                    {
                        listaEvidencias.Add(new Testimonio(
                            idEvidencia, descripcion, fecha,
                            $"Testigo {j}", "Alto"));
                    }
                    else
                    {
                        listaEvidencias.Add(new Grabacion(
                            idEvidencia, descripcion, fecha, 3, true));
                    }
                }

                _casos.Add(new Caso(
                    i,
                    $"Operación Caso #{i}",
                    $"Investigación formal sobre actividades delictivas número {i}",
                    true,
                    sospechosoAsignado,
                    investigadorAsignado,
                    listaEvidencias));
            }

            // El siguiente ID se calcula a partir de los casos precargados.
            foreach (Caso caso in _casos)
            {
                if (caso.Id >= _proximoIdCaso)
                {
                    _proximoIdCaso = caso.Id + 1;
                }
            }
        }

        // REGISTRAR SOSPECHOSO
        public void RegistrarSospechoso(Sospechoso nuevoSospechoso)
        {
            if (nuevoSospechoso == null)
            {
                throw new Exception("El sospechoso no puede ser nulo");
            }

            nuevoSospechoso.Valida();

            if (_sospechosos.Contains(nuevoSospechoso))
            {
                throw new Exception("Ya existe un sospechoso con esa cedula");
            }

            _sospechosos.Add(nuevoSospechoso);
        }

        // AGREGAR EVIDENCIA A CASO
        public void AgregarEvidenciaACaso(Caso unCaso, Evidencia evidencia)
        {
            if (unCaso == null || evidencia == null)
            {
                throw new Exception("El caso o la evidencia no pueden ser nulos");
            }

            if (unCaso.Evidencias == null)
            {
                unCaso.Evidencias = new List<Evidencia>();
            }

            unCaso.Evidencias.Add(evidencia);
        }

        // ALTA INVESTIGADOR
        public bool AltaInvestigador(string mail, string contrasenia,
            string nombre, RolInvestigador rol)
        {
            if (string.IsNullOrWhiteSpace(mail) ||
                string.IsNullOrWhiteSpace(contrasenia) ||
                string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            foreach (Investigador i in _investigadores)
            {
                if (i.Mail.Equals(mail, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            Investigador nuevo = new Investigador(
                mail, contrasenia, nombre, rol);

            _investigadores.Add(nuevo);

            return true;
        }

        // LOGIN
        public Investigador login(string mail, string contrasenia)
        {
            foreach (Investigador i in _investigadores)
            {
                if (i.Mail.Equals(mail, StringComparison.OrdinalIgnoreCase)
                    && i.Contrasenia == contrasenia)
                {
                    return i;
                }
            }

            return null;
        }

        // OBTENER TODOS LOS INVESTIGADORES
        public List<Investigador> ObtenerInvestigadores()
        {
            return _investigadores;
        }

        // OBTENER TODOS LOS SOSPECHOSOS
        public List<Sospechoso> ObtenerSospechosos()
        {
            return _sospechosos;
        }

        // OBTENER TODOS LOS CASOS
        public List<Caso> ObtenerCasos()
        {
            return _casos;
        }

        // SOSPECHOSOS CON ANTECEDENTES
        public List<Sospechoso> ObtenerSospechososConAntecedentes()
        {
            List<Sospechoso> resultado = new List<Sospechoso>();

            foreach (Sospechoso s in _sospechosos)
            {
                if (s.Antecedente)
                {
                    resultado.Add(s);
                }
            }

            return resultado;
        }

        // ALTA CASO CON ID AUTOMATICO
        public void AltaCaso(Caso c)
        {
            if (c == null)
            {
                throw new Exception("El caso no puede ser nulo");
            }

            c.validar();

            if (c.Sospechoso == null || c.Investigador == null)
            {
                throw new Exception("Debe indicar sospechoso y detective");
            }

            if (c.Investigador.Rol != RolInvestigador.DETECTIVE)
            {
                throw new Exception("El investigador asignado debe ser detective");
            }

            // El ID se asigna solo cuando el caso es valido.
            c.Id = _proximoIdCaso;
            _casos.Add(c);
            _proximoIdCaso++;
        }

        // SOSPECHOSOS MAYORES A UNA EDAD
        public List<Sospechoso> ObtenerSospechososPorEdad(int edad)
        {
            List<Sospechoso> resultado = new List<Sospechoso>();

            if (edad < 0)
            {
                throw new Exception("La edad no puede ser negativa");
            }

            foreach (Sospechoso s in _sospechosos)
            {
                if (s.CalcularEdad() > edad)
                {
                    resultado.Add(s);
                }
            }

            return resultado;
        }

        // CASOS ASIGNADOS A UN DETECTIVE
        public List<Caso> ObtenerCasosPorMailInvestigador(string mail)
        {
            List<Caso> resultado = new List<Caso>();

            if (string.IsNullOrWhiteSpace(mail))
            {
                return resultado;
            }

            foreach (Caso c in _casos)
            {
                if (c.Investigador != null &&
                    c.Investigador.Mail.Equals(mail, StringComparison.OrdinalIgnoreCase))
                {
                    resultado.Add(c);
                }
            }

            // Ordenar casos por nombre ascendente
            for (int i = 0; i < resultado.Count - 1; i++)
            {
                for (int j = i + 1; j < resultado.Count; j++)
                {
                    if (string.Compare(resultado[i].Nombre,
                        resultado[j].Nombre,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Caso auxiliar = resultado[i];
                        resultado[i] = resultado[j];
                        resultado[j] = auxiliar;
                    }
                }
            }

            return resultado;
        }
    }
}
