using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using MusicHubMVC.Models;

// Carrega as variáveis de ambiente.
Env.Load();



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configura a conexão com o banco de dados.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    )
);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => 
    {
        options.LoginPath = "/Login/Index"; // ajuste para a rota da sua tela de login
        options.AccessDeniedPath = "/Home/Visitantes";
        // quando tentar acessar uma área que precisa estar logado
        options.LoginPath = "/Login/Index";

        // quando a pessoa estiver logada, mas não te permissão para entrar na pagina
        options.AccessDeniedPath = "/Login/AcessoNegado";

        // Tempo de duração do login caso o usuario fique sem mexer no site
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        // reseta o tempo caso o usuario navegue na pagina
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();


builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();


var app = builder.Build();

//! CODIGO TEMPORÁRIO PARA MUDAR AS SENHAS DO BANCO PARA HASH
// Código temporário para atualizar as senhas de teste.
using (var scope = app.Services.CreateScope())
{
    // Obtém o contexto do banco de dados.
    var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();


    // Obtém o serviço responsável pela geração do hash.
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();


    // Busca os usuários que ainda possuem a senha de teste em texto puro.
    var usuarios = contexto.Usuario
        .Where(u => u.Senha == "123456")
        .ToList();


    foreach (var usuario in usuarios)
    {
        // Gera o hash da senha do usuário.
        usuario.Senha = passwordHasher.HashPassword(usuario, usuario.Senha);
    }


    // Salva as alterações no banco de dados.
    contexto.SaveChanges();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Visitantes}/{id?}")
    .WithStaticAssets();


app.Run();
