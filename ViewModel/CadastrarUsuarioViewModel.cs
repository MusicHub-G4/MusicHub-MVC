using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModel;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "informe sua data de nascimento.")]
    public DateOnly? DataNascimento { get; set; }

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o nome de usuário.")]
    public string NomeUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme sua senha.")]
    public string ConfirmarSenha { get; set; } = string.Empty;
}