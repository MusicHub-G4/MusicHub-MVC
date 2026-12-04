using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string? Nacionalidade { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Usuario IdAdministradorNavigation { get; set; } = null!;

    public virtual Musica? Musica { get; set; }

    public virtual ICollection<Genero> IdGenero { get; set; } = new List<Genero>();
}
