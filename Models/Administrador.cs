using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Administrador
{
    public int IdUsuario { get; set; }

    public string NomeArtistico { get; set; } = null!;

    public string BannerURL { get; set; } = null!;

    public string EstiloMusical { get; set; } = null!;

    public int AnoInicioCarreira { get; set; }

    public string CPF { get; set; } = null!;

    public string? Nacionalidade { get; set; }

    public string? Biografia { get; set; }
    
    public int OuvintesMensais { get; set; }

    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();
    
    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Genero> IdGenero { get; set; } = new List<Genero>();
}
