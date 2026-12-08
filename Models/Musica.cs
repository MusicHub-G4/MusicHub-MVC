using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int? IdAlbum { get; set; }

    public int IdAdministrador { get; set; }

    public string? NomeMusica { get; set; }

    public int? Duracao { get; set; }

    public DateTime? DataPublicacao { get; set; }

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();
}
