using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Data;

// namespace MusicHubMVC.Controllers
// {
//     public class GeneroController : Controller
//     {
//             private readonly AppDbContext _context;

//         public GeneroController(AppDbContext context)
//         {
//             _context = context;
//         }

//         public IActionResult Index(int? id)
//         {
//             var todosGeneros = _context.Genero.ToList();

//                 try
//             {
//                 todosGeneros = _context.Genero.ToList();
//             }
//             catch
//             {
//                 // Se o banco ainda não estiver configurado neste PC, a página abre com os dados padrão
//             }


//             ViewBag.TodosGeneros = todosGeneros;

//             var generoAtual = id.HasValue
//                 ? _context.Genero.FirstOrDefault(g => g.IdGenero == id.Value)
//                 : todosGeneros.FirstOrDefault();

//                 return View(generoAtual);
//         }
//     }
// }
   


   using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers
{
    public class GeneroController : Controller
    {
        public IActionResult Index(int? id)
        {
            // Lista vazia temporária para a View abrir com o fallback visual
            ViewBag.TodosGeneros = new List<Genero>();

            return View((Genero?)null);
        }
    }
}