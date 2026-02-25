using GestionDeAviones.Model;
using GestionDeAviones.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionDeAviones.UI.Controllers
{
    public class GestionDeAvionesController : Controller
    {
        private readonly ServicioDeAvionesApi _servicio;

        public GestionDeAvionesController(ServicioDeAvionesApi servicio)
        {
            _servicio = servicio;
        }

        // LISTA GENERAL
        public async Task<IActionResult> Index()
        {
            var lista = await _servicio.ObtengaLaLista();
            return View(lista);
        }

        // DETALLE
        public async Task<IActionResult> Details(int id)
        {
            var avion = await _servicio.ObtengaElAvion(id);
            return View(avion);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(Avion avion)
        {
            avion.Estado = 1; // Siempre inicia activo
            await _servicio.Agregue(avion);
            return RedirectToAction("Index");
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var avion = await _servicio.ObtengaElAvion(id);
            return View(avion);
        }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(Avion avion)
        {
            await _servicio.Edite(avion);
            return RedirectToAction("Index");
        }

        // ACTIVOS
        public async Task<IActionResult> Activos()
        {
            var lista = await _servicio.ObtengaLaListaDeActivos();
            return View(lista);
        }

        // INACTIVOS
        public async Task<IActionResult> InActivos()
        {
            var lista = await _servicio.ObtengaLaListaDeInActivos();
            return View(lista);
        }

        // DESACTIVAR
        public async Task<IActionResult> DesActive(int id)
        {
            await _servicio.DesActive(id);
            return RedirectToAction("Index");
        }

        // ACTIVAR
        public async Task<IActionResult> Active(int id)
        {
            await _servicio.Active(id);
            return RedirectToAction("Index");
        }
    }
}