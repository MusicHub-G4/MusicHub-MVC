using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string? NomeMusica { get; set; }

    public int? Duracao { get; set; }

    public DateTime? DataPublicacao { get; set; }

    public virtual Favorito? Favorito { get; set; }

    public virtual Album IdMusica1 { get; set; } = null!;

    public virtual Administrador IdMusicaNavigation { get; set; } = null!;

    public virtual Playlist? Playlist { get; set; }
}
