using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModel;

namespace MusicHubMVC.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        const int itensPorLista = 10;
        const string emailAriana = "arianagrande12@email.com";

        var artistas = _context.Administrador
            .AsNoTracking()
            .Where(a => a.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(a => a.IdUsuarioNavigation.Email == emailAriana)
            .ThenBy(a => Guid.NewGuid())
            .Select(a => new CardHomeViewModel(
                a.NomeArtistico,
                !string.IsNullOrEmpty(a.IdUsuarioNavigation.FotoURL)
                    ? a.IdUsuarioNavigation.FotoURL
                    : a.BannerURL))
            .Take(itensPorLista);

        var topArtistas = await artistas.ToListAsync(cancellationToken);
        var artistasMaisOuvidos = await artistas.ToListAsync(cancellationToken);

        var albuns = await _context.Album
            .AsNoTracking()
            .Where(a => a.Titulo != null && a.Titulo != "" &&
                a.IdAdministradorNavigation.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(a => a.AnoLancamento.HasValue)
            .ThenByDescending(a => !string.IsNullOrEmpty(a.FotoCapa))
            .ThenByDescending(a => a.AnoLancamento)
            .Select(a => new CardHomeViewModel(
                a.Titulo + " - " + a.IdAdministradorNavigation.NomeArtistico, a.FotoCapa))
            .Take(itensPorLista)
            .ToArrayAsync(cancellationToken);
        Random.Shared.Shuffle(albuns);

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.NomePlaylist != null && p.NomePlaylist != "" &&
                p.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(p => !string.IsNullOrEmpty(p.CapaPlaylist))
            .ThenBy(p => Guid.NewGuid())
            .Select(p => new CardHomeViewModel(p.NomePlaylist!, p.CapaPlaylist))
            .Take(itensPorLista)
            .ToListAsync(cancellationToken);

        var musicas = await _context.Musica
            .AsNoTracking()
            .Where(m => m.NomeMusica != null && m.NomeMusica != "" &&
                m.IdAdministradorNavigation.IdUsuarioNavigation.Excluido != true)
            .OrderByDescending(m => m.IdAlbumNavigation != null &&
                !string.IsNullOrEmpty(m.IdAlbumNavigation.FotoCapa))
            .ThenBy(m => Guid.NewGuid())
            .Select(m => new CardHomeViewModel(
                m.NomeMusica + " - " + m.IdAdministradorNavigation.NomeArtistico,
                m.IdAlbumNavigation == null ? null : m.IdAlbumNavigation.FotoCapa))
            .Take(itensPorLista)
            .ToListAsync(cancellationToken);

        return View(new HomeIndexViewModel(topArtistas, artistasMaisOuvidos, albuns, playlists, musicas));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Visitantes()
    {
        return View();
    }
}
