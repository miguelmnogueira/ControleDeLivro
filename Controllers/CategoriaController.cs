using Microsoft.AspNetCore.Mvc;

namespace ControleDeLivro.Controllers
{
    public class CategoriaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
