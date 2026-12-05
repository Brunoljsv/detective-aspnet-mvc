
using Consola;
using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class UsuarioController : Controller
    {
        private Sistema nuevoSistema;

        public UsuarioController(Sistema sistema)
        {
            nuevoSistema = sistema;
        }

        [HttpGet]
        public IActionResult RegistrarUsuario()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegistrarUsuario(string mail, string pass, string nombre)
        {
            if (string.IsNullOrWhiteSpace(mail) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(nombre))
            {
                ViewBag.msg = "Todos los campos son obligatorios";
                return View();
            }

            bool registrado = nuevoSistema.AltaInvestigador(
                mail, pass, nombre, RolInvestigador.DETECTIVE);

            if (registrado)
            {
                Investigador investigador = nuevoSistema.login(mail, pass);

                if (investigador != null)
                {
                    HttpContext.Session.SetString("Mail", investigador.Mail);
                    HttpContext.Session.SetString("Rol", investigador.Rol.ToString());

                    return RedirectToAction("Index", "Home");
                }

                ViewBag.msg = "No se pudo iniciar sesión";
                return View();
            }

            ViewBag.msg = "El mail ya está registrado";
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string mail, string pass)
        {
            if (string.IsNullOrWhiteSpace(mail) ||
                string.IsNullOrWhiteSpace(pass))
            {
                ViewBag.msg = "Debe ingresar mail y contraseña";
                return View();
            }

            Investigador investigador = nuevoSistema.login(mail, pass);

            if (investigador != null)
            {
                HttpContext.Session.SetString("Mail", investigador.Mail);
                HttpContext.Session.SetString("Rol", investigador.Rol.ToString());

                return RedirectToAction("Index", "Home");
            }

            ViewBag.msg = "Datos incorrectos";
            return View();
        }

        [HttpGet]
        public IActionResult Perfil()
        {
            string mail = HttpContext.Session.GetString("Mail");

            if (string.IsNullOrEmpty(mail))
            {
                return RedirectToAction("Login");
            }

            foreach (Investigador i in nuevoSistema.ObtenerInvestigadores())
            {
                if (i.Mail == mail)
                {
                    return View(i);
                }
            }

            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
