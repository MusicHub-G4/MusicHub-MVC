using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string? Nome { get; set; }

    public string Email { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string? FotoURL { get; set; }

    public int? Plano { get; set; }

    public bool? Excluido { get; set; }

    public DateTime? DataCadastro { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual ICollection<Favorito> Favorito { get; set; } = new List<Favorito>();

    public virtual Ouvinte? Ouvinte { get; set; }

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Social> Social { get; set; } = new List<Social>();
    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();
}
