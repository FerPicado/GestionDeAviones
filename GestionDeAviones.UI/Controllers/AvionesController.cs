using GestionDeAviones.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionDeAviones.UI.Controllers
{
    public class AvionesController : Controller
    {
        private readonly ServicioDeAvionesApi _servicio;

        public AvionesController(ServicioDeAvionesApi servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _servicio.ObtengaLaLista();
            return View(lista);
        }
    }
}
