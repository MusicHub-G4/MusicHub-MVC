using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Data;

namespace MusicHubMVC.Controllers
{
    public class FavoritoController : Controller
    {
        private readonly AppDbContext _context;

        public FavoritoController (AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Favorito (int? id)
        {
            var todosFavoritos = _context.Favorito.ToList();

            ViewBag.TodosFavoritos = todosFavoritos;

            var favorito = id.HasValue
                ? _context.Favorito.FirstOrDefault(f => f.IdFavorito == id.Value)
                : todosFavoritos.FirstOrDefault();

                return View(favorito);
        }
    }
 }
