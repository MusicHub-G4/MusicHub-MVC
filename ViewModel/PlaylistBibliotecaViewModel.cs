using MusicHubMVC.Models;

namespace MusicHubMVC.ViewModel;

public record PlaylistBibliotecaViewModel(
    string Filtro,
    string Ordem,
    IReadOnlyList<Playlist> Playlists,
    IReadOnlyList<Album> Albuns,
    IReadOnlyList<Administrador> Artistas,
    Playlist? PlaylistAtual,
    IReadOnlyList<Musica> Musicas);
