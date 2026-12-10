using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModel
{
    public class EditarUsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [StringLength(45)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(50)]
        public string? NomeUsuario { get; set; }

        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve possuir pelo menos 6 caracteres.")]
        public string? Senha { get; set; }

        [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmarSenha { get; set; } = string.Empty;

        public string TipoUsuario { get; set; } = string.Empty;


        public DateOnly? DataNascimento { get; set; }

        public DateTime DataCadastro { get; } = DateTime.Now;

        public IFormFile? FotoURL { get; set; }

        public string? FotoAtual { get; set; }


        public int? Plano { get; set; }


        // Administrador
        public IFormFile? BannerURL { get; set; }

        public string? BannerAtual { get; set; }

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

}