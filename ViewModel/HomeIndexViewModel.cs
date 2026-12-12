namespace MusicHubMVC.ViewModel;

public record HomeIndexViewModel(
    IReadOnlyList<CardHomeViewModel> TopArtistas,
    IReadOnlyList<CardHomeViewModel> ArtistasMaisOuvidos,
    IReadOnlyList<CardHomeViewModel> Albuns,
    IReadOnlyList<CardHomeViewModel> Playlists,
    IReadOnlyList<CardHomeViewModel> Musicas);

public record CardHomeViewModel(string Titulo, string? ImagemUrl);
