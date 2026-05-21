using Microsoft.AspNetCore.Mvc;

namespace HotelRapidProject.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
