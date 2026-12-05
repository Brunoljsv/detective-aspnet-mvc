using Consola;
using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class SospechosoController : Controller
    {
        private Sistema nuevoSistema;

        public SospechosoController(Sistema sistema)
        {
            nuevoSistema = sistema;
        }

        [HttpGet]
        public IActionResult MostrarTodosLosSospechososPorEdad(int? edad)
        {
            if (HttpContext.Session.GetString("Mail") == null)
                return RedirectToAction("Login", "Usuario");

            if (HttpContext.Session.GetString("Rol") != "DETECTIVE")
                return StatusCode(403);

            List<Sospechoso> resultado;
            if (edad.HasValue && edad.Value < 0)
            {
                ViewBag.msg = "La edad no puede ser negativa";
                resultado = nuevoSistema.ObtenerSospechosos();
            }
            else if (edad.HasValue)
            {
                resultado = nuevoSistema.ObtenerSospechososPorEdad(edad.Value);
            }
            else
            {
                resultado = nuevoSistema.ObtenerSospechosos();
            }

            return View("SospechosoEdad", resultado);
        }
    }
}
