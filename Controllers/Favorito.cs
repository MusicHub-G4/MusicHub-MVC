using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MusicHubMVC.Controllers
{
    public class Favorito : Controller
    {

        public IActionResult Index(int? id)
        {
            // Lista vazia temporária para a View abrir com o fallback visual
            ViewBag.listaFavoritos = new List<Favorito>();

            return View("Favorito");
        }

    }
}
