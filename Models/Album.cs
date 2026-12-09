using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int IdAdministrador { get; set; }

    public string? Titulo { get; set; }

    public string? FotoCapa { get; set; }

    public DateTime? AnoLancamento { get; set; }

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();
}
