using System.Collections.Generic;

namespace MusicHubMVC.Models.ViewModels;

public class ArtistasIndexViewModel
{
    public List<ArtistaCardViewModel> Artistas { get; set; } = new();
    public List<string> GenerosDisponiveis { get; set; } = new();

    // Mantém os filtros preenchidos na tela após pesquisar
    public string? BuscaAtual { get; set; }
    public string? GeneroAtual { get; set; }
    public string OrdemAtual { get; set; } = "ouvintes";
}

public class ArtistaCardViewModel
{
    public int IdArtista { get; set; }
    public string NomeArtistico { get; set; } = string.Empty;
    public string? FotoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string EstiloMusical { get; set; } = string.Empty;
    public int OuvintesMensais { get; set; }
    public int TotalAlbuns { get; set; }
    public bool Favorito { get; set; }

    public string OuvintesFormatados =>
        OuvintesMensais >= 1_000_000
            ? $"{OuvintesMensais / 1_000_000.0:0.#} mi ouvintes/mês"
            : OuvintesMensais >= 1_000
                ? $"{OuvintesMensais / 1_000.0:0.#} mil ouvintes/mês"
                : $"{OuvintesMensais} ouvintes/mês";
}