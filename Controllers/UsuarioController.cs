using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        if (model.TipoUsuario != "Convidado" && model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");
        }

        // Valida se o email já existe
        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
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

        // Valida dados do convidado
        if (model.TipoUsuario == "Convidado")
        {
            // Valida o nome de usuário
            if (string.IsNullOrWhiteSpace(model.NomeUsuario))
            {
                ModelState.AddModelError("NomeUsuario", "Informe seu nome de usuário.");
            }
            else
            {
                bool nomeUsuarioExiste = await _context.Usuario.AnyAsync(u => u.NomeUsuario == model.NomeUsuario);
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
            Excluido = false,
            // NomeUsuario e DataNascimento ficam na tabela Usuario
            NomeUsuario = model.TipoUsuario == "Convidado" ? model.NomeUsuario : null,
            DataNascimento = model.TipoUsuario == "Convidado" && model.DataNascimento.HasValue
            ? model.DataNascimento.Value.ToDateTime(TimeOnly.MinValue)
            : null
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

        if (model.TipoUsuario == "Convidado")
        {
            Convidado convidado = new Convidado
            {
                IdConvidadoNavigation = usuario,
            };

            _context.Convidado.Add(convidado);
        }

        if (model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
                IdAdministradorNavigation = usuario,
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

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca, string? tipoUsuario, bool? excluido)
    {
        // Cria a consulta dos usuários e seus relacionamentos (JOIN)
        var consulta = _context.Usuario
            // Carrega os dados de Convidado associados ao usuário (se houver)
            .Include(u => u.Convidado)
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
        if (tipoUsuario == "Convidado")
        {
            consulta = consulta.Where(u => u.Convidado != null);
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
    public async Task<IActionResult> Editar(int id)
    {
        // Busca o usuário pelo ID, incluindo os relacionamentos com Convidado e Administrador
        var usuario = await _context.Usuario
            .Include(u => u.Convidado)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        // Verifica se o usuário existe
        if (usuario == null)
        {
            return NotFound();
        }

        // Cria a view model para edição do usuário
        var model = new EditarUsuarioViewModel
        {
            // Dados comuns
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            NomeUsuario = usuario.NomeUsuario,
            Email = usuario.Email,
            Senha = usuario.Senha,
            TipoUsuario = usuario.Convidado != null ? "Convidado" : "Administrador",
            FotoURL = usuario.FotoURL,

            // Dados específicos
            DataNascimento = usuario.Convidado?.DataNascimento
                     ?? usuario.Administrador?.DataNascimento,

        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
    {

        var usuario = await _context.Usuario
        .Include(u => u.Aluno)
        .Include(u => u.Administrador)
        .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

        if (usuario == null)
        {
            return NotFound();
        }

        model.TipoUsuario = usuario.Administrador != null ? "Administrador" : "Aluno";

        model.CaminhoFoto = usuario.CaminhoFoto;

        bool emailExiste = await _context.Usuario
        .AnyAsync(u =>
        u.Email == model.Email &&
        u.IdUsuario != model.IdUsuario);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        }

        if (usuario.Aluno != null)
        {
            if (string.IsNullOrWhiteSpace(model.Matricula))
            {
                ModelState.AddModelError("Matricula", "Informe a matrícula.");
            }
            else
            {
                bool matriculaExiste = await _context.Aluno
                .AnyAsync(a =>
                a.Matricula == model.Matricula &&
                a.IdAluno != model.IdUsuario);

                if (matriculaExiste)
                {
                    ModelState.AddModelError("Matricula", "Esta matrícula já está cadastrada");
                }
            }

            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento");
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Now))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }

            bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

            if (!cursoExiste)
            {
                ModelState.AddModelError("IdCurso", "Selecione um curso válido.");
            }
        }

        if (usuario.Administrador != null)
        {
            if (string.IsNullOrWhiteSpace(model.NIF))
            {
                ModelState.AddModelError("NIF", "Informe o NIF.");
            }
            else
            {
                bool nifExiste = await _context.Administrador
                .AnyAsync(a =>
                a.NIF == model.NIF &&
                a.IdAdministrador != model.IdUsuario);

                if (nifExiste)
                {
                    ModelState.AddModelError("NIF", "Este NIF já está cadastrado.");
                }
            }
        }
        if (model.Foto != null)
        {
            // obtém a extensão do arquivo e converte para letras minúsculas.
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            // Verifica se a extensão do arquivo está entre as permitidas
            // Contains(extensao) -> verifica se determinado valor está dentro do array, retorna true ou false.
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido");
            }
        }

        // Verifica se existem erros de validação
        if (!ModelState.IsValid)
        {
            // temos que carregar os cursos novamente, pois o viewbag não mantém os dados entre as requisições
            // para preencher o select novamente, precisamos chamar CarregarCursos(); novamente
            await CarregarCursos();
            return View(model);
        }

        // Atualiza os dados do usuário
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;

        if (!string.IsNullOrWhiteSpace(model.Senha))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
        }
        // Atualiza dados específicos do aluno
        if (usuario.Aluno != null)
        {
            usuario.Aluno.Celular = model.Celular;
            usuario.Aluno.DataNascimento = model.DataNascimento!.Value;
            usuario.Aluno.Matricula = model.Matricula!;
            usuario.Aluno.IdCurso = model.IdCurso!.Value;
        }


        // Atualiza dados específicos do adm
        if (usuario.Administrador != null)
        {
            usuario.Administrador.NIF = model.NIF!;
        }

        if (model.Foto != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = "/imgs/usuarios/" + nomeArquivo;
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso";

        // Redireciona para a listagem de usuários
        return RedirectToAction("Index");
    }


}

