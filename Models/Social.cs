using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Social
{
    public int IdSocial { get; set; }

    public string? Link { get; set; }

    public TimeOnly? Duracao { get; set; }

    public virtual Usuario IdSocial1 { get; set; } = null!;

    public virtual Convidado IdSocialNavigation { get; set; } = null!;
}
