using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModel;

namespace MusicHubMVC.Controllers;

public class PlaylistController : Controller
{
    private const string EmailCuradoria = "curadoria@musichub.example";
    private static readonly string[] NomesPlaylistsFixas = ["Rock Classics", "Pop Hits", "Old Hits"];
    private readonly AppDbContext _context;

    public PlaylistController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        int? id,
        string filtro = "playlist",
        string ordem = "recentes",
        CancellationToken cancellationToken = default)
    {
        filtro = filtro is "todas" or "album" or "artista" ? filtro : "playlist";
        ordem = ordem == "nome" ? ordem : "recentes";

        var playlists = await _context.Playlist.AsNoTracking()
            .Where(p => p.IdUsuarioNavigation.Email == EmailCuradoria &&
                p.IdUsuarioNavigation.Excluido != true &&
                p.NomePlaylist != null && NomesPlaylistsFixas.Contains(p.NomePlaylist))
            .OrderBy(p => p.IdPlaylist)
            .ToListAsync(cancellationToken);

        var playlistsFixas = NomesPlaylistsFixas
            .Select(nome => playlists.FirstOrDefault(p => string.Equals(p.NomePlaylist, nome, StringComparison.OrdinalIgnoreCase)))
            .OfType<Playlist>()
            .ToList();

        var albuns = await _context.Album.AsNoTracking()
            .Include(a => a.IdAdministradorNavigation)
            .Where(a => a.Titulo != null && a.Titulo != "" &&
                a.IdAdministradorNavigation.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(a => !string.IsNullOrEmpty(a.FotoCapa) && a.AnoLancamento.HasValue)
            .ThenByDescending(a => a.AnoLancamento)
            .ThenBy(a => a.IdAlbum)
            .Take(4)
            .ToListAsync(cancellationToken);

        var artistas = await _context.Administrador.AsNoTracking()
            .Include(a => a.IdUsuarioNavigation)
            .Where(a => a.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(a => a.OuvintesMensais)
            .ThenBy(a => a.IdUsuario)
            .Take(4)
            .ToListAsync(cancellationToken);

        Playlist? playlistAtual = null;
        IReadOnlyList<Musica> musicas = [];

        if (id.HasValue)
        {
            var idUsuario = ObterIdUsuarioLogado();
            playlistAtual = playlistsFixas.FirstOrDefault(p => p.IdPlaylist == id.Value);
            if (playlistAtual == null && idUsuario.HasValue)
            {
                playlistAtual = await _context.Playlist.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.IdPlaylist == id.Value && p.IdUsuario == idUsuario.Value, cancellationToken);
            }

            if (playlistAtual == null)
            {
                return NotFound();
            }

            musicas = await _context.Musica.AsNoTracking()
                .Include(m => m.IdAdministradorNavigation)
                .Where(m => m.IdPlaylist.Any(p => p.IdPlaylist == id.Value))
                .OrderBy(m => m.IdMusica)
                .ToListAsync(cancellationToken);
        }

        if (ordem == "nome")
        {
            playlistsFixas = playlistsFixas.OrderBy(p => p.NomePlaylist).ToList();
            albuns = albuns.OrderBy(a => a.Titulo).ToList();
            artistas = artistas.OrderBy(a => a.NomeArtistico).ToList();
        }

        return View("Playlist", new PlaylistBibliotecaViewModel(
            filtro, ordem, playlistsFixas, albuns, artistas, playlistAtual, musicas));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(string? nome, CancellationToken cancellationToken)
    {
        var idUsuario = ObterIdUsuarioLogado();
        if (!idUsuario.HasValue)
        {
            return Challenge();
        }

        nome = nome?.Trim();
        if (string.IsNullOrEmpty(nome) || nome.Length > 150)
        {
            return BadRequest();
        }

        var novaPlaylist = new Playlist
        {
            IdUsuario = idUsuario.Value,
            NomePlaylist = nome
        };

        _context.Playlist.Add(novaPlaylist);
        await _context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index), new { id = novaPlaylist.IdPlaylist });
    }

    private int? ObterIdUsuarioLogado()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(id, out int idUsuario) ? idUsuario : null;
    }
}
