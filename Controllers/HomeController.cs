using Microsoft.AspNetCore.Mvc;

namespace CrudEntity.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}