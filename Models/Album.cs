using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public string? Titulo { get; set; }

    public string? FotoCapa { get; set; }

    public DateTime? AnoLancamento { get; set; }

    public virtual Administrador IdAlbumNavigation { get; set; } = null!;

    public virtual Musica? Musica { get; set; }
}
