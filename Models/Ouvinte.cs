using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Ouvinte
{
    public int IdUsuario { get; set; }

    public string? NomeUsuario { get; set; }

    public DateTime? DataNascimento { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Social> Social { get; set; } = new List<Social>();
}
