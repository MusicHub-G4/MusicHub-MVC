using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string NomeArtistico { get; set; } = null!;

    public string BannerURL { get; set; } = null!;

    public string EstiloMusical { get; set; } = null!;

    public int AnoInicioCarreira { get; set; }

    public string CPF { get; set; } = null!;

    public string? Nacionalidade { get; set; }

    public string? Biografia { get; set; }

    public virtual Album? Album { get; set; }

    public virtual Usuario IdAdministradorNavigation { get; set; } = null!;

    public virtual Musica? Musica { get; set; }

    public virtual ICollection<Genero> IdGenero { get; set; } = new List<Genero>();
}