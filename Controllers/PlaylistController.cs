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

public async Task<IActionResult> Index(int? id)
{
    var todasAsPlaylists = _context.Playlist.ToList();


    ViewBag.TodasAsPlaylists = todasAsPlaylists;


    var playlistAtual = id.HasValue
        ? todasAsPlaylists.FirstOrDefault(p => p.IdPlaylist == id.Value)
        : todasAsPlaylists.FirstOrDefault();


    var musicasDaPlaylist = new List<Musica>();


    if (playlistAtual != null)
    {
        var connection = _context.Database.GetDbConnection();
        bool fecharConexao = connection.State == ConnectionState.Closed;


        try
        {
            if (fecharConexao)
                await connection.OpenAsync();


            using var command = connection.CreateCommand();


            command.CommandText =
                "SELECT IdMusica FROM PlaylistMusica WHERE IdPlaylist = @IdPlaylist";


            var parametro = command.CreateParameter();
            parametro.ParameterName = "@IdPlaylist";
            parametro.Value = playlistAtual.IdPlaylist;


            command.Parameters.Add(parametro);


            using var reader = await command.ExecuteReaderAsync();


            var idsMusicas = new List<int>();


            while (await reader.ReadAsync())
            {
                idsMusicas.Add(reader.GetInt32(0));
            }


            musicasDaPlaylist = _context.Musica
                .Where(m => idsMusicas.Contains(m.IdMusica))
                .ToList();
        }
        finally
        {
            if (fecharConexao)
                await connection.CloseAsync();
        }
    }


    ViewBag.MusicasPlaylist = musicasDaPlaylist;


    return View(playlistAtual);
}
    }
}



