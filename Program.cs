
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

// Configura a autenticação por cookies.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Rota da tela de login.
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Home/Visitantes";
        // Rota de acesso negado.
        options.AccessDeniedPath = "/Login/AcessoNegado";

        // Tempo de duração do login.
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        // Renova o tempo de login durante a navegação.
        options.SlidingExpiration = true;
    });

// Configura a autorização.
builder.Services.AddAuthorization();

// Configura o serviço de criptografia de senhas.
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
