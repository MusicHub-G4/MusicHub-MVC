using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Social
{
    public int IdSocial { get; set; }

    public int IdUsuario { get; set; }

    public int? IdOuvinte { get; set; }

    public string? Link { get; set; }

    public TimeOnly? Duracao { get; set; }

    public virtual Ouvinte? IdOuvinteNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
