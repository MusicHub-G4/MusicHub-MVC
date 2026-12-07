using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModel;

public class CadastrarUsuarioViewModel
{
    // --- CAMPOS COMUNS ---
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme sua senha.")]
    [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo de usuário.")]
    public string TipoUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a URL da foto de perfil.")]
    public IFormFile? FotoURL { get; set; }

    public int? Plano { get; set; }

    public DateTime DataCadastro { get; } = DateTime.Now;

    // Convidado
    [StringLength(50)]
    public string? NomeUsuario { get; set; }

    public DateOnly? DataNascimento { get; set; }

    // Administrador
    public IFormFile? BannerURL { get; set; }

    [StringLength(100)]
    public string? NomeArtistico { get; set; }

    [StringLength(100)]
    public string? EstiloMusical { get; set; }

    public int? AnoInicioCarreira { get; set; }

    [StringLength(14)]
    public string? CPF { get; set; }

    [StringLength(60)]
    public string? Nacionalidade { get; set; }

    [StringLength(500)]
    public string? Biografia { get; set; }
}