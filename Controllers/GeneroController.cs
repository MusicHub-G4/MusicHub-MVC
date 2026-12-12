using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers
{
    public class GeneroController : Controller
    {
            private readonly AppDbContext _context;

        public GeneroController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? id)
        {

            
            var todosGeneros = _context.Genero.ToList();

            ViewBag.TodosGeneros = todosGeneros;

            var generoAtual = id.HasValue
                ? _context.Genero.FirstOrDefault(g => g.IdGenero == id.Value)
                : todosGeneros.FirstOrDefault(g => string.Equals(g.Nome_Genero, "Rock", StringComparison.OrdinalIgnoreCase))
                    ?? todosGeneros.FirstOrDefault();

                string Genero = generoAtual?.Nome_Genero ?? "Rock";

                return View("Rock", generoAtual);
        }

            public IActionResult Teste()
            {
                var generoTeste = new Genero{
                IdGenero = 1,
                Nome_Genero = "Rock"
            };

            return View("Rock", generoTeste);
            }
        
    }
}
   


//    using Microsoft.AspNetCore.Mvc;
// using MusicHubMVC.Models;

// namespace MusicHubMVC.Controllers
// {
//     public class GeneroController : Controller
//     {
//         public IActionResult Index(int? id)
//         {
//             // Lista vazia temporária para a View abrir com o fallback visual
//             ViewBag.TodosGeneros = new List<Genero>();

//             return View((Genero?)null);
//         }
//     }
// }
