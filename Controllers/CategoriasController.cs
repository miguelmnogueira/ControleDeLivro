using ControleDeLivro.Data;
using ControleDeLivro.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeLivro.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categorias = _context.Categorias.ToList();
            return View(categorias);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Add(categoria);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoria);
        }

        public IActionResult Edit(int id)
        {
            Categoria cat = _context.Categorias.Find(id);
            return View(cat);
        }
        [HttpPost]
        public IActionResult Edit(Categoria cat)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Update(cat);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(cat);
        }

        public IActionResult Delete()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Categoria cat = _context.Categorias.Find(id);
            _context.Categorias.Remove(cat);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
