
using Consola;
using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class CasoController : Controller
    {
        private Sistema nuevoSistema;

        public CasoController(Sistema sistema)
        {
            nuevoSistema = sistema;
        }

        // ALTA CASO - SOLO FISCAL
        [HttpGet]
        public IActionResult AltaCaso()
        {
            if (HttpContext.Session.GetString("Mail") == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            if (HttpContext.Session.GetString("Rol") != "FISCAL")
            {
                return StatusCode(403);
            }

            CargarListas();
            return View("AltaCasos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AltaCaso(string nombre,
            string descripcion, bool estado,
            string cedulaSospechoso, string mailDetective)
        {
            if (HttpContext.Session.GetString("Mail") == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            if (HttpContext.Session.GetString("Rol") != "FISCAL")
            {
                return StatusCode(403);
            }

            CargarListas();

            try
            {
                if (string.IsNullOrWhiteSpace(nombre) ||
                    string.IsNullOrWhiteSpace(descripcion))
                {
                    throw new Exception("Los datos del caso son incorrectos");
                }

                Sospechoso sospechoso = null;
                Investigador detective = null;

                // BUSCAR SOSPECHOSO POR CEDULA
                foreach (Sospechoso s in nuevoSistema.ObtenerSospechosos())
                {
                    if (s.Cedula == cedulaSospechoso)
                    {
                        sospechoso = s;
                    }
                }

                // BUSCAR DETECTIVE POR MAIL
                foreach (Investigador i in nuevoSistema.ObtenerInvestigadores())
                {
                    if (i.Mail == mailDetective &&
                        i.Rol == RolInvestigador.DETECTIVE)
                    {
                        detective = i;
                    }
                }

                if (sospechoso == null)
                {
                    throw new Exception("Debe seleccionar un sospechoso válido");
                }

                if (detective == null)
                {
                    throw new Exception("Debe seleccionar un detective válido");
                }

                // CREAR EL CASO
                List<Evidencia> evidencias = new List<Evidencia>();

                Caso nuevoCaso = new Caso(
                    0,
                    nombre,
                    descripcion,
                    estado,
                    sospechoso,
                    detective,
                    evidencias
                );

                nuevoSistema.AltaCaso(nuevoCaso);

                ViewBag.msg = "Caso registrado correctamente. ID: " + nuevoCaso.Id;
            }
            catch (Exception ex)
            {
                ViewBag.msg = ex.Message;
            }

            return View("AltaCasos");
        }

        // CARGAR SOSPECHOSOS Y DETECTIVES PARA LOS COMBOS
        private void CargarListas()
        {
            ViewBag.Sospechosos = nuevoSistema.ObtenerSospechosos();

            List<Investigador> detectives = new List<Investigador>();

            foreach (Investigador i in nuevoSistema.ObtenerInvestigadores())
            {
                if (i.Rol == RolInvestigador.DETECTIVE)
                {
                    detectives.Add(i);
                }
            }

            ViewBag.Detectives = detectives;
        }

        // VER CASOS ASIGNADOS AL DETECTIVE
        [HttpGet]
        public IActionResult MostrarCasosDetective()
        {
            string mail = HttpContext.Session.GetString("Mail");

            if (string.IsNullOrEmpty(mail))
            {
                return RedirectToAction("Login", "Usuario");
            }

            if (HttpContext.Session.GetString("Rol") != "DETECTIVE")
            {
                return StatusCode(403);
            }

            List<Caso> casos =
                nuevoSistema.ObtenerCasosPorMailInvestigador(mail);

            return View(casos);
        }

        // VER TODOS LOS CASOS - SOLO FISCAL
        [HttpGet]
        public IActionResult MostrarCasosFiscal()
        {
            if (HttpContext.Session.GetString("Mail") == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            if (HttpContext.Session.GetString("Rol") != "FISCAL")
            {
                return StatusCode(403);
            }

            List<Caso> casos = nuevoSistema.ObtenerCasos();

            return View(casos);
        }

        // VER DETALLES DE UN CASO - SOLO FISCAL
        [HttpGet]
        public IActionResult Detalles(int id)
        {
            if (HttpContext.Session.GetString("Mail") == null)
            {
                return RedirectToAction("Login", "Usuario");
            }

            if (HttpContext.Session.GetString("Rol") != "FISCAL")
            {
                return StatusCode(403);
            }

            foreach (Caso c in nuevoSistema.ObtenerCasos())
            {
                if (c.Id == id)
                {
                    return View(c);
                }
            }

            return NotFound();
        }
    }
}
