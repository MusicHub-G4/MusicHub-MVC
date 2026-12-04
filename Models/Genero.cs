using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string? Nome_Genero { get; set; }

    public virtual ICollection<Administrador> IdAdministrador { get; set; } = new List<Administrador>();
}
