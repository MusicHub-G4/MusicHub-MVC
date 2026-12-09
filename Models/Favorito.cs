using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Favorito
{
    public int IdFavorito { get; set; }

    public int IdUsuario { get; set; }

    public int IdMusica { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
