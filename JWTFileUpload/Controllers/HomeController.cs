using Microsoft.AspNetCore.Mvc;

namespace JWTFileUpload.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
