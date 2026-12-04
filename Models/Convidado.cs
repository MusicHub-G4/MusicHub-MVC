using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Convidado
{
    public int IdConvidado { get; set; }

    public virtual Usuario IdConvidadoNavigation { get; set; } = null!;

    public virtual Social? Social { get; set; }
}
