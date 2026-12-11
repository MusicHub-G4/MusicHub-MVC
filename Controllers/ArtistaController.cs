using Microsoft.AspNetCore.Mvc;

namespace MusicHubMVC.Controllers
{
    public class ArtistaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}