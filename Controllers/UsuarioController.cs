using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModel;

namespace MusicHubMVC.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(
        AppDbContext context,
        IWebHostEnvironment environment,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        // Valida o tipo de usuário
        if (model.TipoUsuario != "Ouvinte" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");
        }

        // Dados básicos obrigatórios
        if (string.IsNullOrWhiteSpace(model.Nome))
            ModelState.AddModelError("Nome", "Informe seu nome completo.");

        // Valida se o email já existe
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            ModelState.AddModelError("Email", "Informe seu e-mail.");
        }
        else 
        {
            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);
            
            if (emailExiste)
            {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }
        }

        if (string.IsNullOrWhiteSpace(model.Senha))
        {
            ModelState.AddModelError("Senha", "Informe uma senha.");
        }
        else if (model.Senha.Length < 6)
        {
            ModelState.AddModelError("Senha", "A senha deve ter no mínimo 6 caracteres.");
        }

        if (model.Senha != model.ConfirmarSenha)
        {
            ModelState.AddModelError("ConfirmarSenha", "As senhas não coincidem.");
        }

        if (model.FotoURL != null)
        {
            // obtém a extensão do arquivo e converte para letras minúsculas.
            var extensao = Path.GetExtension(model.FotoURL.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            // Verifica se a extensão do arquivo está entre as permitidas
            // Contains(extensao) -> verifica se determinado valor está dentro do array, retorna true ou false.
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("FotoURL", "Formato de imagem inválido.");
            }
        }

        // Valida dados do Ouvinte
        if (model.TipoUsuario == "Ouvinte")
        {
            // Valida o nome de usuário
            if (string.IsNullOrWhiteSpace(model.NomeUsuario))
            {
                ModelState.AddModelError("NomeUsuario", "Informe seu nome de usuário.");
            }
            else
            {
                bool nomeUsuarioExiste = await _context.Ouvinte.AnyAsync(u => u.NomeUsuario == model.NomeUsuario);
                if (nomeUsuarioExiste)
                {
                    ModelState.AddModelError("NomeUsuario", "Este nome de usuário já está sendo usado.");
                }
            }

            // Valida data de nascimento
            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe sua data de nascimento.");
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }
        }

        // Valida dados do administrador
        if (model.TipoUsuario == "Administrador")
        {
            if (string.IsNullOrWhiteSpace(model.NomeArtistico))
            {
                ModelState.AddModelError("NomeArtistico", "Informe seu nome artístico.");
            }

            if (model.BannerURL == null || model.BannerURL.Length == 0)
            {
                ModelState.AddModelError("BannerURL", "O banner do artista é obrigatório.");
            }
            else
            {
                // obtém a extensão do arquivo e converte para letras minúsculas.
                var extensao = Path.GetExtension(model.BannerURL.FileName).ToLower();

                string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                // Verifica se a extensão do arquivo está entre as permitidas
                // Contains(extensao) -> verifica se determinado valor está dentro do array, retorna true ou false.
                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("BannerURL", "Formato de imagem inválido.");
                }
            }

            if (string.IsNullOrWhiteSpace(model.EstiloMusical))
            {
                ModelState.AddModelError("EstiloMusical", "Informe seu estilo musical.");
            }

            if (!model.AnoInicioCarreira.HasValue)
            {
                ModelState.AddModelError("AnoInicioCarreira", "Informe o ano de incio da sua carreira.");
            }

            if (string.IsNullOrWhiteSpace(model.Nacionalidade))
            {
                ModelState.AddModelError("Nacionalidade", "Informe sua nacionalidade.");
            }

            if (!model.AnoInicioCarreira.HasValue)
            {
                ModelState.AddModelError("AnoInicioCarreira", "Informe o ano de início da sua carreira.");
            }
            else if (model.AnoInicioCarreira.Value < 1900 || model.AnoInicioCarreira.Value > DateTime.Today.Year)
            {
                ModelState.AddModelError("AnoInicioCarreira", "Ano de início de carreira inválido.");
            }

            if (string.IsNullOrWhiteSpace(model.CPF))
            {
                ModelState.AddModelError("CPF", "Informe seu CPF.");
            }
            else
            {
                bool cpfExiste = await _context.Administrador.AnyAsync(a => a.CPF == model.CPF);

                if (cpfExiste)
                {
                    ModelState.AddModelError("CPF", "Esse CPF já está cadastrado.");
                }
            }
        }

        if (model.Senha != model.ConfirmarSenha)
        {
            ModelState.AddModelError("ConfirmarSenha", "As senhas não coicidem.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        Usuario usuario = new Usuario
        {
            Nome = model.Nome,
            Email = model.Email,
            DataCadastro = DateTime.Now,
            Plano = 1,
            Excluido = false
        };

        // gera o hash da senha
        usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

        // Verifica se uma foto de perfil foi enviada
        if (model.FotoURL != null && model.FotoURL.Length > 0)
        {
            var pastaFoto = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
            Directory.CreateDirectory(pastaFoto);

            var extensaoFoto = Path.GetExtension(model.FotoURL.FileName).ToLower();
            var nomeArquivoFoto = Guid.NewGuid().ToString() + extensaoFoto;
            var caminhoFoto = Path.Combine(pastaFoto, nomeArquivoFoto);

            using (var stream = new FileStream(caminhoFoto, FileMode.Create))
            {
                await model.FotoURL.CopyToAsync(stream);
            }

            // Mesma variável 'usuario' criada acima
            usuario.FotoURL = "/imgs/usuarios/" + nomeArquivoFoto;
        }

        _context.Usuario.Add(usuario);

        if (model.TipoUsuario == "Ouvinte")
        {
            Ouvinte ouvinte = new Ouvinte
            {
                IdUsuarioNavigation = usuario,
                NomeUsuario = model.NomeUsuario!,
                DataNascimento = model.DataNascimento!.Value.ToDateTime(TimeOnly.MinValue)
            };

            _context.Ouvinte.Add(ouvinte);
        }

        if (model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
                IdUsuarioNavigation = usuario,
                NomeArtistico = model.NomeArtistico!,
                EstiloMusical = model.EstiloMusical!,
                AnoInicioCarreira = model.AnoInicioCarreira!.Value,
                CPF = model.CPF!,
                Nacionalidade = model.Nacionalidade,
                Biografia = model.Biografia
            };

            if (model.BannerURL != null && model.BannerURL.Length > 0)
            {
                var pastaBanner = Path.Combine(_environment.WebRootPath, "imgs", "banners");
                Directory.CreateDirectory(pastaBanner);

                var extensaoBanner = Path.GetExtension(model.BannerURL.FileName).ToLower();
                var nomeArquivoBanner = Guid.NewGuid().ToString() + extensaoBanner;
                var caminhoBanner = Path.Combine(pastaBanner, nomeArquivoBanner);

                using (var stream = new FileStream(caminhoBanner, FileMode.Create))
                {
                    await model.BannerURL.CopyToAsync(stream);
                }

                administrador.BannerURL = "/imgs/banners/" + nomeArquivoBanner;
            }

            _context.Administrador.Add(administrador);
        }

        // Salva o usuário e seu respectivo perfil (adm ou conv)
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário cadastrado com sucesso";

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, string? tipoUsuario, bool? excluido)
    {
        // Cria a consulta dos usuários e seus relacionamentos (JOIN)
        var consulta = _context.Usuario
            // Carrega os dados de ouvinte associados ao usuário (se houver)
            .Include(u => u.Ouvinte)
            // Carrega os dados de Administrador/Artista associados ao usuário (se houver)
            .Include(u => u.Administrador)
            // Permite adicionar filtros dinamicamente antes de executar a query no banco
            .AsQueryable();

        // se existir alguma coisa na busca, vai procurar por email, nome ou curso
        if (!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca)
            );
        }

        // Filtra pelo tipo de usuário
        if (tipoUsuario == "Ouvinte")
        {
            consulta = consulta.Where(u => u.Ouvinte != null);
        }
        else if (tipoUsuario == "Administrador")
        {
            consulta = consulta.Where(u => u.Administrador != null);
        }

        // Filtra pelo status do usuário
        if (excluido.HasValue)
        {
            consulta = consulta.Where(u => u.Excluido == excluido.Value);
        }

        // Mantém os valores preenchidos nos campos de busca e filtros
        ViewBag.Busca = busca;
        ViewBag.TipoUsuario = tipoUsuario;
        ViewBag.Excluido = excluido;

        // Executa a consulta e ordena os usuários pelo nome
        var usuarios = await consulta
            .OrderBy(u => u.Nome)
            .ToListAsync();

        // Retorna a visualização da index(listagem de usuários), com os usuários encontrados (com filtro ou não).
        return View(usuarios);
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        // Obtem o ID do usuário autenticado
        var idUsuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Impede que o adm exclua a própria conta
        if (idUsuarioLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode excluir sua própria conta";

            return RedirectToAction("Index");
        }

        // Busca usuário pelo ID
        var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);

        // Verifica se o usuário existe
        if (usuario == null)
        {
            return NotFound();
        }

        // Realiza a exclusão lógica do usuário
        usuario.Excluido = true;

        // Salva a alteração no banco de dados
        await _context.SaveChangesAsync();

        // Define mensagem de sucesso
        TempData["Sucesso"] = "Usuário excluído com sucesso";

        // Redireciona para a listagem de usuários.
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> EditarPerfil(int id)
    {
        // Busca o usuário pelo ID, incluindo os relacionamentos com Ouvinte e Administrador
        var usuario = await _context.Usuario
            .Include(u => u.Ouvinte)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        // Verifica se o usuário existe
        if (usuario == null)
        {
            return NotFound();
        }

        var model = new EditarPerfilViewModel
        {
            // Dados comuns
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome ?? "",
            Email = usuario.Email,
            FotoAtual = usuario.FotoURL,
            Plano = usuario.Plano,
            TipoUsuario = usuario.Ouvinte != null ? "Ouvinte" : "Administrador",

            // Dados específicos de Ouvinte
            NomeUsuario = usuario.Ouvinte?.NomeUsuario,
            DataNascimento = usuario.Ouvinte?.DataNascimento != null
                ? DateOnly.FromDateTime(usuario.Ouvinte.DataNascimento.Value)
                : null,

            // Dados específicos de Administrador
            BannerAtual = usuario.Administrador?.BannerURL,
            NomeArtistico = usuario.Administrador?.NomeArtistico,
            EstiloMusical = usuario.Administrador?.EstiloMusical,
            AnoInicioCarreira = usuario.Administrador?.AnoInicioCarreira,
            CPF = usuario.Administrador?.CPF,
            Nacionalidade = usuario.Administrador?.Nacionalidade,
            Biografia = usuario.Administrador?.Biografia
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditarPerfil(EditarPerfilViewModel model)
    {

        var usuario = await _context.Usuario
        .Include(u => u.Ouvinte)
        .Include(u => u.Administrador)
        .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

        if (usuario == null)
        {
            return NotFound();
        }

        model.TipoUsuario = usuario.Administrador != null ? "Administrador" : "Ouvinte";

        model.FotoAtual = usuario.FotoURL;

        bool emailExiste = await _context.Usuario
        .AnyAsync(u =>
        u.Email == model.Email &&
        u.IdUsuario != model.IdUsuario);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        }

        if (!string.IsNullOrWhiteSpace(model.Senha))
        {
            if (model.Senha != model.ConfirmarSenha)
            {
                ModelState.AddModelError("ConfirmarSenha", "As senhas não coincidem.");
            }
        }

        if (usuario.Ouvinte != null)
        {
            if (string.IsNullOrWhiteSpace(model.NomeUsuario))
            {
                ModelState.AddModelError("NomeUsuario", "Informe o nome de usuário.");
            }
            else
            {
                bool nomeUsuarioExiste = await _context.Ouvinte
                    .AnyAsync(o =>
                        o.NomeUsuario == model.NomeUsuario &&
                        o.IdUsuario != model.IdUsuario);

                if (nomeUsuarioExiste)
                {
                    ModelState.AddModelError("NomeUsuario", "Este nome de usuário já está em uso.");
                }
            }

            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.");
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }
        }

        if (usuario.Administrador != null)
        {
            if (string.IsNullOrWhiteSpace(model.CPF))
            {
                ModelState.AddModelError("CPF", "Informe o CPF.");
            }
            else
            {
                bool cpfExiste = await _context.Administrador
                    .AnyAsync(a =>
                        a.CPF == model.CPF &&
                        a.IdUsuario != model.IdUsuario);

                if (cpfExiste)
                {
                    ModelState.AddModelError("CPF", "Este CPF já está cadastrado.");
                }
            }

            // Aqui perimte que dois artistas tenham o mesmo nome
            if (string.IsNullOrWhiteSpace(model.NomeArtistico))
            {
                ModelState.AddModelError("NomeArtistico", "Informe o nome artístico.");
            }

            if (string.IsNullOrWhiteSpace(model.EstiloMusical))
            {
                ModelState.AddModelError("EstiloMusical", "Informe o estilo musical.");
            }

            if (!model.AnoInicioCarreira.HasValue)
            {
                ModelState.AddModelError("AnoInicioCarreira", "Informe o ano de início da carreira.");
            }
        }

        if (model.FotoURL != null)
        {
            // obtém a extensão do arquivo e converte para letras minúsculas.
            var extensao = Path.GetExtension(model.FotoURL.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            // Verifica se a extensão do arquivo está entre as permitidas
            // Contains(extensao) -> verifica se determinado valor está dentro do array, retorna true ou false.
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("FotoURL", "Formato de imagem inválido");
            }
        }

        if (model.BannerURL != null)
        {
            // obtém a extensão do arquivo e converte para letras minúsculas.
            var extensao = Path.GetExtension(model.BannerURL.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            // Verifica se a extensão do arquivo está entre as permitidas
            // Contains(extensao) -> verifica se determinado valor está dentro do array, retorna true ou false.
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("BannerURL", "Formato de imagem inválido");
            }
        }

        // Verifica se existem erros de validação
        if (!ModelState.IsValid)
        {
            model.FotoAtual = usuario.FotoURL;
            model.BannerAtual = usuario.Administrador?.BannerURL;
            return View(model);
        }

        // Atualiza os dados do usuário
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;

        if (!string.IsNullOrWhiteSpace(model.Senha))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
        }
        // Atualiza dados específicos do ouvinte
        if (usuario.Ouvinte != null)
        {
            usuario.Ouvinte.NomeUsuario = model.NomeUsuario!;
            usuario.Ouvinte.DataNascimento = model.DataNascimento!.Value.ToDateTime(TimeOnly.MinValue);
        }


        // Atualiza dados específicos do adm
        if (usuario.Administrador != null)
        {
            usuario.Administrador.CPF = model.CPF!;
            usuario.Administrador.NomeArtistico = model.NomeArtistico!;
            usuario.Administrador.EstiloMusical = model.EstiloMusical!;
            usuario.Administrador.AnoInicioCarreira = model.AnoInicioCarreira!.Value;
            usuario.Administrador.Nacionalidade = model.Nacionalidade;
            usuario.Administrador.Biografia = model.Biografia;

            // Upload do Banner (apenas Administrador)
            if (model.BannerURL != null)
            {
                var pastaBanner = Path.Combine(_environment.WebRootPath, "imgs", "banners");

                Directory.CreateDirectory(pastaBanner);

                var extensaoBanner = Path.GetExtension(model.BannerURL.FileName).ToLower();

                var nomeArquivoBanner = Guid.NewGuid().ToString() + extensaoBanner;

                var caminhoBanner = Path.Combine(pastaBanner, nomeArquivoBanner);

                using (var stream = new FileStream(caminhoBanner, FileMode.Create))
                {
                    await model.BannerURL.CopyToAsync(stream);
                }

                usuario.Administrador.BannerURL = "/imgs/banners/" + nomeArquivoBanner;
            }
        }

        // Upload da Foto de Perfil (comum para Ouvinte e Administrador)
        if (model.FotoURL != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.FotoURL.FileName).ToLower();

            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.FotoURL.CopyToAsync(stream);
            }

            usuario.FotoURL = "/imgs/usuarios/" + nomeArquivo;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Perfil"); // ou a Action de destino após salvar
    }

    [HttpGet]
    public async Task<IActionResult> Perfil(int id)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Ouvinte)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        return View(usuario);
    }


}

