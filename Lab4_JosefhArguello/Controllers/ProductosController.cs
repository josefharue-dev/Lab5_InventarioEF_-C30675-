using Lab4_JosefhArguello.Models;
using Lab4_JosefhArguello.Data;
using Microsoft.AspNetCore.Mvc;

namespace Lab4_JosefhArguello.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository _repo;

        public ProductosController(IProductoRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var productos = _repo.ObtenerTodos();
            return View(productos);
        }

        public IActionResult Detalles(int id)
        {
            var producto = _repo.ObtenerPorId(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            _repo.Agregar(producto);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var producto = _repo.ObtenerPorId(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost]
        public IActionResult Editar(Producto producto)
        {
            if (!ModelState.IsValid)
                return View(producto);

            _repo.Actualizar(producto);
            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            var producto = _repo.ObtenerPorId(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost, ActionName("Eliminar")]
        public IActionResult EliminarConfirmado(int id)
        {
            _repo.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
