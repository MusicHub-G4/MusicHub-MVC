using System;

namespace MusicHubMVC.Models;

public partial class FavoritoArtista
{
    public int IdUsuario { get; set; }

    public int IdAdministrador { get; set; }

    public DateTime DataFavorito { get; set; }

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}