using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Models;

namespace MusicHubMVC.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Favorito> Favorito { get; set; }

    public virtual DbSet<FavoritoArtista> FavoritoArtista { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Social> Social { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.CPF, "UQ_Administrador_CPF").IsUnique();

            entity.Property(e => e.IdUsuario).ValueGeneratedNever();
            entity.Property(e => e.BannerURL)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Biografia).IsUnicode(false);
            entity.Property(e => e.CPF)
                .HasMaxLength(14)
                .IsUnicode(false);
            entity.Property(e => e.EstiloMusical)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nacionalidade)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeArtistico)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.OuvintesMensais).HasDefaultValue(0, "DF_Administrador_OuvintesMensais");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdUsuario)
                .HasConstraintName("FK_Administrador_Usuario");

            entity.HasMany(d => d.IdGenero).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "AdministradorGenero",
                    r => r.HasOne<Genero>().WithMany()
                        .HasForeignKey("IdGenero")
                        .HasConstraintName("FK_AdministradorGenero_Genero"),
                    l => l.HasOne<Administrador>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .HasConstraintName("FK_AdministradorGenero_Administrador"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdGenero");
                    });
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum);

            entity.Property(e => e.FotoCapa)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Administrador");
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(e => e.IdFavorito);

            entity.HasIndex(e => new { e.IdUsuario, e.IdMusica }, "UQ_Favorito_Usuario_Musica").IsUnique();

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_Favorito_Musica");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Favorito_Usuario");
        });

        modelBuilder.Entity<FavoritoArtista>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdAdministrador });

            entity.Property(e => e.DataFavorito).HasDefaultValueSql("(getdate())", "DF_FavoritoArtista_Data");

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FavoritoArtista_Administrador");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_FavoritoArtista_Usuario");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero);

            entity.Property(e => e.Nome_Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica);

            entity.Property(e => e.NomeMusica)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Administrador");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_Musica_Album");
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.Property(e => e.IdUsuario).ValueGeneratedNever();
            entity.Property(e => e.NomeUsuario)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Ouvinte)
                .HasForeignKey<Ouvinte>(d => d.IdUsuario)
                .HasConstraintName("FK_Ouvinte_Usuario");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist);

            entity.Property(e => e.CapaPlaylist)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.QuantSalvamento).HasDefaultValue(0, "DF_Playlist_QuantSalvamento");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Playlist_Usuario");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "PlaylistMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_PlaylistMusica_Musica"),
                    l => l.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .HasConstraintName("FK_PlaylistMusica_Playlist"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdMusica");
                    });
        });

        modelBuilder.Entity<Social>(entity =>
        {
            entity.HasKey(e => e.IdSocial);

            entity.Property(e => e.Link)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Social)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_Social_Ouvinte");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Social)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Social_Usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.DataCadastro).HasDefaultValueSql("(getdate())", "DF_Usuario_DataCadastro");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Excluido).HasDefaultValue(false, "DF_Usuario_Excluido");
            entity.Property(e => e.FotoURL)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}