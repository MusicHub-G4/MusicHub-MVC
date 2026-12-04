using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public string? NomePlaylist { get; set; }

    public int? QuantSalvamento { get; set; }

    public string? CapaPlaylist { get; set; }

    public virtual Usuario IdPlaylist1 { get; set; } = null!;

    public virtual Musica IdPlaylistNavigation { get; set; } = null!;
}
