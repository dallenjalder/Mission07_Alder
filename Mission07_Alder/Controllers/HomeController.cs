using Microsoft.AspNetCore.Mvc;

namespace Mission07_Alder.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetToKnowJoel()
        {
            return View();
        }
    }
}