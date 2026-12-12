using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.Models.ViewModels;

namespace MusicHubMVC.Controllers;

public class ArtistasController : Controller
{
    private readonly AppDbContext _context;

    public ArtistasController(AppDbContext context)
    {
        _context = context;
    }

    private int? ObterIdUsuarioLogado()
    {
        var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claimId, out int id) ? id : null;
    }

    // GET: /Artistas?busca=...&genero=...&ordem=...
    public async Task<IActionResult> Index(string? busca, string? genero, string ordem = "ouvintes")
    {
        int idUsuarioLogado = ObterIdUsuarioLogado() ?? 0;

        var query = _context.Administrador
            .AsNoTracking()
            .Where(a => a.IdUsuarioNavigation.Excluido != true);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            string termo = busca.Trim();
            query = query.Where(a =>
                a.NomeArtistico.Contains(termo) ||
                a.EstiloMusical.Contains(termo));
        }

        if (!string.IsNullOrWhiteSpace(genero) && !genero.Equals("Todos", StringComparison.OrdinalIgnoreCase))
        {
            if (genero.Equals("Favoritos", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a => a.FavoritoArtista.Any(f => f.IdUsuario == idUsuarioLogado));
            }
            else
            {
                query = query.Where(a =>
                    a.EstiloMusical == genero ||
                    a.IdGenero.Any(g => g.Nome_Genero == genero));
            }
        }

        query = ordem switch
        {
            "az" => query.OrderBy(a => a.NomeArtistico),
            "za" => query.OrderByDescending(a => a.NomeArtistico),
            "albuns" => query.OrderByDescending(a => a.Album.Count),
            _ => query.OrderByDescending(a => a.OuvintesMensais)
        };

        var artistas = await query
            .Select(a => new ArtistaCardViewModel
            {
                IdArtista = a.IdUsuario,
                NomeArtistico = a.NomeArtistico,
                FotoUrl = !string.IsNullOrEmpty(a.IdUsuarioNavigation.FotoURL)
                    ? a.IdUsuarioNavigation.FotoURL
                    : a.BannerURL,
                BannerUrl = a.BannerURL,
                EstiloMusical = a.EstiloMusical,
                OuvintesMensais = a.OuvintesMensais,
                TotalAlbuns = a.Album.Count,
                Favorito = idUsuarioLogado != 0 &&
                           a.FavoritoArtista.Any(f => f.IdUsuario == idUsuarioLogado)
            })
            .ToListAsync();

        var generos = await _context.Genero
            .AsNoTracking()
            .Where(g => g.Nome_Genero != null)
            .OrderBy(g => g.Nome_Genero)
            .Select(g => g.Nome_Genero!)
            .ToListAsync();

        var viewModel = new ArtistasIndexViewModel
        {
            Artistas = artistas,
            GenerosDisponiveis = generos,
            BuscaAtual = busca,
            GeneroAtual = string.IsNullOrWhiteSpace(genero) ? "Todos" : genero,
            OrdemAtual = ordem
        };

        return View(viewModel);
    }

    // POST: /Artistas/AlternarFavorito
    [HttpPost]
    public async Task<IActionResult> AlternarFavorito(int idArtista)
    {
        int? idUsuarioLogado = ObterIdUsuarioLogado();

        if (idUsuarioLogado == null)
        {
            return Unauthorized();
        }

        var existente = await _context.FavoritoArtista
            .FirstOrDefaultAsync(f => f.IdUsuario == idUsuarioLogado.Value && f.IdAdministrador == idArtista);

        bool agoraFavorito;

        if (existente != null)
        {
            _context.FavoritoArtista.Remove(existente);
            agoraFavorito = false;
        }
        else
        {
            _context.FavoritoArtista.Add(new FavoritoArtista
            {
                IdUsuario = idUsuarioLogado.Value,
                IdAdministrador = idArtista,
                DataFavorito = DateTime.Now
            });
            agoraFavorito = true;
        }

        await _context.SaveChangesAsync();
        return Json(new { favorito = agoraFavorito });
    }
}