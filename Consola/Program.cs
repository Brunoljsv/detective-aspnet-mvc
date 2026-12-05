using System;
using System.Collections.Generic;
using Dominio;

namespace Consola
{
    internal class Program
    {
        static Sistema sistema = new Sistema();

        //MENU DE CONSOLA
        static void Main(string[] args)
        {
            string opcion = "";

            while (opcion != "7")
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("       SISTEMA DE GESTION FISCALIA        ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1 - Casos y evidencias");
                Console.WriteLine("2 - Sospechosos");
                Console.WriteLine("3 - Investigadores");
                Console.WriteLine("4 - Casos por investigador");
                Console.WriteLine("5 - Alta de sospechoso");
                Console.WriteLine("6 - Sospechosos con antecedentes");
                Console.WriteLine("7 - Salir");
                Console.WriteLine("==========================================");
                Console.Write("Ingrese una opcion: ");

                opcion = Console.ReadLine();

                //OPCION Q INGRESA EL USUARIO
                switch (opcion)
                {
                    case "1":
                        MostrarCasos();
                        break;
                    case "2":
                        MostrarSospechosos();
                        break;
                    case "3":
                        MostrarInvestigadores();
                        break;
                    case "4":
                        BuscarCasosInvestigador();
                        break;
                    case "5":
                        AltaSospechoso();
                        break;
                    case "6":
                        MostrarSospechososAntecedentes();
                        break;
                    case "7":
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }

                if (opcion != "7")
                {
                    Console.WriteLine("\nPresione ENTER para continuar...");
                    Console.ReadLine();
                }
            }
        }

        // MUESTRA INVESTIGADORES
        static void MostrarInvestigadores()
        {
            Console.Clear();
            Console.WriteLine("=== INVESTIGADORES ===");
            var investigadores = sistema.ObtenerInvestigadores();

            if (investigadores.Count == 0)
            {
                Console.WriteLine("No hay investigadores cargados en el sistema.");
                return;
            }

            foreach (var inv in investigadores)
            {
                Console.WriteLine($"* {inv.Nombre} ({inv.Rol}) - Mail: {inv.Mail}");
            }
        }

        // MUESTRA CASOS
        static void MostrarCasos()
        {
            Console.Clear();
            Console.WriteLine("=== CASOS REGISTRADOS ===");
            var casos = sistema.ObtenerCasos();

            if (casos.Count == 0)
            {
                Console.WriteLine("No hay casos registrados.");
                return;
            }

            foreach (var c in casos)
            {
                Console.WriteLine($"\nCaso ID #{c.Id} - {c.Nombre}");
                Console.WriteLine($"Descripcion: {c.Descripcion}");
                Console.WriteLine($"Investigador a cargo: {c.Investigador?.Nombre} ({c.Investigador?.Rol})");
                Console.WriteLine($"Sospechoso: {c.Sospechoso?.Nombre} - CI: {c.Sospechoso?.Cedula}");

                Console.WriteLine("Evidencias:");
                if (c.Evidencias != null && c.Evidencias.Count > 0)
                {
                    foreach (var e in c.Evidencias)
                    {
                        Console.WriteLine($"   - [{e.Id}] {e.GetType().Name}: {e.Descripcion} (Fecha: {e.FechaRecoleccion:dd/MM/yyyy})");
                    }
                }
                else
                {
                    Console.WriteLine("   (Sin evidencias registradas)");
                }
                Console.WriteLine("--------------------------------------------------");
            }
        }

        // MUESTRA LISTADO COMPLETO SOSPECHOSOS
        static void MostrarSospechosos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTADO DE SOSPECHOSOS ===");
            var sospechosos = sistema.ObtenerSospechosos();

            if (sospechosos.Count == 0)
            {
                Console.WriteLine("No hay sospechosos registrados.");
                return;
            }

            foreach (var s in sospechosos)
            {
                string tieneAntecedentes = s.Antecedente ? "SI" : "NO";
                Console.WriteLine($"CI: {s.Cedula} | Nombre: {s.Nombre} | F. Nac: {s.FechaNacimiento:dd/MM/yyyy} | Antecedentes: {tieneAntecedentes}");
            }
        }

        //FILTRO DE BUSQUEDA DE CASOS X INVESTIGADOR
        static void BuscarCasosInvestigador()
        {
            Console.Clear();
            Console.WriteLine("=== CASOS POR INVESTIGADOR ===");

            Console.Write("Ingrese el mail del investigador: ");
            string Mail = Console.ReadLine();

            var casos = sistema.ObtenerCasosPorMailInvestigador(Mail);

            if (casos == null || casos.Count == 0)
            {
                Console.WriteLine($"\nNo se encontraron casos vinculados al mail '{Mail}'.");
            }
            else
            {
                Console.WriteLine("\nResultados:");
                foreach (var c in casos)
                {
                    Console.WriteLine($" - ID: {c.Id} | Titulo: {c.Nombre} | Investigador: {c.Investigador?.Nombre}");
                }
            }
        }

        // SOLICITA DATOS PARA DAR EL ALTA DE UN SOSPECHOSO NUEVO
        static void AltaSospechoso()
        {
            Console.Clear();
            Console.WriteLine("=== ALTA DE SOSPECHOSO ===");

            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine();

            Console.Write("Cedula: ");
            string cedula = Console.ReadLine();

            Console.Write("Fecha de nacimiento (dd/mm/yyyy): ");
            string inputFecha = Console.ReadLine();

            if (!DateTime.TryParse(inputFecha, out DateTime fechaNacimiento))
            {
                Console.WriteLine("\nError: Formato de fecha invalido.");
                return;
            }

            Console.Write("¿Tiene antecedentes? (s/n): ");
            string resp = Console.ReadLine()?.ToLower();
            bool antecedente = resp == "s" || resp == "si";

            try
            {
                Sospechoso s = new Sospechoso(nombre, cedula, fechaNacimiento, antecedente);
                sistema.RegistrarSospechoso(s);
                Console.WriteLine("\nSospechoso ingresado con éxito.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError al registrar: {ex.Message}");
            }
        }

        //MUESTRA SOLAMENTE LOS SOSPECHOSOS CON ANTECEDENTES
        static void MostrarSospechososAntecedentes()
        {
            Console.Clear();
            Console.WriteLine("=== SOSPECHOSOS CON ANTECEDENTES ===");

            var lista = sistema.ObtenerSospechososConAntecedentes();

            if (lista.Count == 0)
            {
                Console.WriteLine("\nNo hay sospechosos con antecedentes cargados.");
                return;
            }

            foreach (var s in lista)
            {
                Console.WriteLine($"- {s.Nombre} (CI: {s.Cedula}) - F. Nacimiento: {s.FechaNacimiento:dd/MM/yyyy}");
            }
        }
    }
}