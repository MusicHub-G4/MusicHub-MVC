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

    public virtual DbSet<Convidado> Convidado { get; set; }

    public virtual DbSet<Favorito> Favorito { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Social> Social { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PK__Administ__2B3E34A846B984D6");

            entity.HasIndex(e => e.CPF, "UQ_Administrador_CPF").IsUnique();

            entity.Property(e => e.IdAdministrador).ValueGeneratedNever();
            entity.Property(e => e.NomeArtistico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BannerURL)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.EstiloMusical)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CPF)
                .HasMaxLength(14)
                .IsUnicode(false);
            entity.Property(e => e.Nacionalidade)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Biografia)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKAdministradorUsuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A220795D68B");

            entity.Property(e => e.IdAlbum).ValueGeneratedOnAdd();
            entity.Property(e => e.AnoLancamento).HasColumnType("datetime");
            entity.Property(e => e.FotoCapa)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAlbumNavigation).WithOne(p => p.Album)
                .HasForeignKey<Album>(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKAlbumAdministrador");
        });

        modelBuilder.Entity<Convidado>(entity =>
        {
            entity.HasKey(e => e.IdConvidado).HasName("PK__Convidad__00F8C14968E2C117");

            entity.Property(e => e.IdConvidado).ValueGeneratedNever();

            entity.Property(e => e.NomeUsuario)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.DataNascimento)
                .HasColumnType("date");

            entity.HasOne(d => d.IdConvidadoNavigation).WithOne(p => p.Convidado)
                .HasForeignKey<Convidado>(d => d.IdConvidado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKConvidadoUsuario");
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(e => e.IdFavorito).HasName("PK__Favorito__39DCEE5000345F3C");

            entity.Property(e => e.IdFavorito).ValueGeneratedOnAdd();

            entity.HasOne(d => d.IdFavoritoNavigation).WithOne(p => p.Favorito)
                .HasForeignKey<Favorito>(d => d.IdFavorito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKMusicaFavorita");

            entity.HasOne(d => d.IdFavorito1).WithOne(p => p.Favorito)
                .HasForeignKey<Favorito>(d => d.IdFavorito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKFavoritoUsuario");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__Genero__0F8349881AC481B3");

            entity.Property(e => e.Nome_Genero)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasMany(d => d.IdAdministrador).WithMany(p => p.IdGenero)
                .UsingEntity<Dictionary<string, object>>(
                    "AdministradorGenero",
                    r => r.HasOne<Administrador>().WithMany()
                        .HasForeignKey("IdAdministrador")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKAdminGenero_Admin"),
                    l => l.HasOne<Genero>().WithMany()
                        .HasForeignKey("IdGenero")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FKAdminGenero_Genero"),
                    j =>
                    {
                        j.HasKey("IdGenero", "IdAdministrador").HasName("AdministadorGenero");
                    });
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA7CECCA4FD");

            entity.Property(e => e.IdMusica).ValueGeneratedOnAdd();
            entity.Property(e => e.DataPublicacao).HasColumnType("datetime");
            entity.Property(e => e.NomeMusica)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdMusicaNavigation).WithOne(p => p.Musica)
                .HasForeignKey<Musica>(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKMusicaAdministrador");

            entity.HasOne(d => d.IdMusica1).WithOne(p => p.Musica)
                .HasForeignKey<Musica>(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKMusicaAlbum");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23BFDEE2FD4");

            entity.Property(e => e.IdPlaylist).ValueGeneratedOnAdd();
            entity.Property(e => e.CapaPlaylist)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPlaylistNavigation).WithOne(p => p.Playlist)
                .HasForeignKey<Playlist>(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKPlaylistMusica");

            entity.HasOne(d => d.IdPlaylist1).WithOne(p => p.Playlist)
                .HasForeignKey<Playlist>(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKPlaylistUsuario");
        });

        modelBuilder.Entity<Social>(entity =>
        {
            entity.HasKey(e => e.IdSocial).HasName("PK__Social__67D892DD19092562");

            entity.Property(e => e.IdSocial).ValueGeneratedOnAdd();
            entity.Property(e => e.Link)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdSocialNavigation).WithOne(p => p.Social)
                .HasForeignKey<Social>(d => d.IdSocial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKSocialConvidado");

            entity.HasOne(d => d.IdSocial1).WithOne(p => p.Social)
                .HasForeignKey<Social>(d => d.IdSocial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKSocialUsuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF9732837640");

            entity.HasIndex(e => e.NomeUsuario, "UQ__Usuario__06940B9ACB1F4146").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534443D08FB").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeUsuario)
                .HasMaxLength(45)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FotoURL)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Excluido)
                .HasDefaultValue(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DataNascimento)
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}