using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }
    
    public string? Nome { get; set; }

    public string? NomeUsuario { get; set; }

    public string Email { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string? FotoURL { get; set; } //

    public int? Plano { get; set; }

    public bool? Excluido { get; set; }

    public DateTime? DataCadastro { get; set; }

    public DateTime? DataNascimento { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual Convidado? Convidado { get; set; }

    public virtual Favorito? Favorito { get; set; }

    public virtual Playlist? Playlist { get; set; }

    public virtual Social? Social { get; set; }
}
