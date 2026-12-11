using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using Microsoft.AspNetCore.Identity;
using MusicHubMVC.ViewModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace MusicHubMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Usuario usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E=mail ou senha inválidos");
                return View(model);
            }

            // verifica se a senha é equivalente ao hash 
            var resultadoSenha = _passwordHasher.VerifyHashedPassword(
                usuario, usuario.Senha, model.Senha
            );

            //verifica se a senha esta incorreta
            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos");
                return View(model);
            }

            // verifica se a senha está correta e atualiza o hash
            if (resultadoSenha == PasswordVerificationResult.Success)
            {
                //gera o novo hash
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

                //salva o novo hash no banco
                await _context.SaveChangesAsync();
            }

            // verifica se esta cadastrado como adm
            bool administrador = await _context.Administrador.AnyAsync(a => a.IdUsuario == usuario.IdUsuario);

            // verifica se esta cadastrado como ouvinte
            bool ouvinte = await _context.Ouvinte.AnyAsync(o => o.IdUsuario == usuario.IdUsuario);

            // coloca o tipo de perfil do usuario na variavel tipoUsuario
            string? tipoUsuario = administrador ? "Administrador" : ouvinte ? "Ouvinte" : null;

            //Cria uma lista de claims com as informações do usuario autenticado
            var claims = new List<Claim>
            {
                //armazena o id
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

                //armazena o nome do usuario
                new Claim(ClaimTypes.Name, usuario.Nome),

                //armazena o email
                new Claim(ClaimTypes.Email, usuario.Email),

                //armazena o tipo de usuario
                new Claim(ClaimTypes.Role, tipoUsuario)
            };

            // Cria a identidade do usuario utilizando as claims

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);


            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // remove os cookies de autenticação
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // redireciona o usuario para a tela de login
            return RedirectToAction("Home", "Visitantes");
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
    }