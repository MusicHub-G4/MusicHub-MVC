using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Favorito
{
    public int IdFavorito { get; set; }

    public virtual Usuario IdFavorito1 { get; set; } = null!;

    public virtual Musica IdFavoritoNavigation { get; set; } = null!;
}
