using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers
{
    public class PlaylistController : Controller
    {
        private readonly AppDbContext _context;

        public PlaylistController (AppDbContext context)
        {
            _context = context;

        }

         public IActionResult Index(int? id)
        {
            var todasAsPlaylists = _context.Playlist.ToList();

            ViewBag.TodasAsPlaylists = todasAsPlaylists;

            var playlistAtual = id.HasValue
                ? _context.Playlist.FirstOrDefault(p => p.IdPlaylist == id.Value)
                : todasAsPlaylists.FirstOrDefault();

                return View(playlistAtual);
        }

    }
}



