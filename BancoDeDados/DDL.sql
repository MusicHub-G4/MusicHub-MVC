-- -- ==========================================================
-- -- DDL COMPLETO - MusicHubMVC
-- -- ==========================================================

-- -- USUARIO
-- CREATE TABLE Usuario (
--     IdUsuario       INT IDENTITY(1,1) NOT NULL,
--     Nome            VARCHAR(150) NULL,
--     Email           VARCHAR(255) NOT NULL,
--     Senha           VARCHAR(255) NOT NULL,
--     FotoURL         VARCHAR(500) NULL,
--     Plano           INT NULL,
--     Excluido        BIT NULL CONSTRAINT DF_Usuario_Excluido DEFAULT 0,
--     DataCadastro    DATETIME2 NULL CONSTRAINT DF_Usuario_DataCadastro DEFAULT GETDATE(),

--     CONSTRAINT PK_Usuario PRIMARY KEY (IdUsuario),
--     CONSTRAINT UQ_Usuario_Email UNIQUE (Email)
-- );

-- -- OUVINTE
-- CREATE TABLE Ouvinte (
--     IdUsuario       INT NOT NULL,
--     NomeUsuario     VARCHAR(100) NULL,
--     DataNascimento  DATETIME2 NULL,

--     CONSTRAINT PK_Ouvinte PRIMARY KEY (IdUsuario),
--     CONSTRAINT FK_Ouvinte_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE
-- );

-- -- ADMINISTRADOR
-- CREATE TABLE Administrador (
--     IdUsuario           INT NOT NULL,
--     NomeArtistico       VARCHAR(150) NOT NULL,
--     BannerURL           VARCHAR(500) NOT NULL,
--     EstiloMusical       VARCHAR(100) NOT NULL,
--     AnoInicioCarreira   INT NOT NULL,
--     CPF                 VARCHAR(14) NOT NULL,
--     Nacionalidade       VARCHAR(100) NULL,
--     Biografia           VARCHAR(MAX) NULL,

--     CONSTRAINT PK_Administrador PRIMARY KEY (IdUsuario),
--     CONSTRAINT UQ_Administrador_CPF UNIQUE (CPF),
--     CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE
-- );

-- -- SOCIAL
-- CREATE TABLE Social (
--     IdSocial    INT IDENTITY(1,1) NOT NULL,
--     IdUsuario   INT NOT NULL,
--     IdOuvinte   INT NULL,
--     Link        VARCHAR(500) NULL,
--     Duracao     TIME NULL,

--     CONSTRAINT PK_Social PRIMARY KEY (IdSocial),
--     CONSTRAINT FK_Social_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE,
--     CONSTRAINT FK_Social_Ouvinte FOREIGN KEY (IdOuvinte)
--         REFERENCES Ouvinte (IdUsuario)
--         ON DELETE NO ACTION
-- );

-- --  GÊNERO MUSICAL
-- CREATE TABLE Genero (
--     IdGenero    INT IDENTITY(1,1) NOT NULL,
--     Nome_Genero VARCHAR(100) NULL,

--     CONSTRAINT PK_Genero PRIMARY KEY (IdGenero)
-- );

-- --  RELAÇÃO N:N ENTRE ADMINISTRADOR E GÊNERO
-- CREATE TABLE AdministradorGenero (
--     IdUsuario   INT NOT NULL,
--     IdGenero    INT NOT NULL,

--     CONSTRAINT PK_AdministradorGenero PRIMARY KEY (IdUsuario, IdGenero),
--     CONSTRAINT FK_AdministradorGenero_Administrador FOREIGN KEY (IdUsuario)
--         REFERENCES Administrador (IdUsuario)
--         ON DELETE CASCADE,
--     CONSTRAINT FK_AdministradorGenero_Genero FOREIGN KEY (IdGenero)
--         REFERENCES Genero (IdGenero)
--         ON DELETE CASCADE
-- );

-- -- ÁLBUM
-- CREATE TABLE Album (
--     IdAlbum         INT IDENTITY(1,1) NOT NULL,
--     IdAdministrador INT NOT NULL,
--     Titulo          VARCHAR(200) NULL,
--     FotoCapa        VARCHAR(500) NULL,
--     AnoLancamento   DATETIME2 NULL,

--     CONSTRAINT PK_Album PRIMARY KEY (IdAlbum),
--     CONSTRAINT FK_Album_Administrador FOREIGN KEY (IdAdministrador)
--         REFERENCES Administrador (IdUsuario)
-- );

-- -- MÚSICA
-- CREATE TABLE Musica (
--     IdMusica        INT IDENTITY(1,1) NOT NULL,
--     IdAlbum         INT NULL,
--     IdAdministrador INT NOT NULL,
--     NomeMusica      VARCHAR(200) NULL,
--     Duracao         INT NULL,
--     DataPublicacao  DATETIME2 NULL,

--     CONSTRAINT PK_Musica PRIMARY KEY (IdMusica),
--     CONSTRAINT FK_Musica_Album FOREIGN KEY (IdAlbum)
--         REFERENCES Album (IdAlbum),
--     CONSTRAINT FK_Musica_Administrador FOREIGN KEY (IdAdministrador)
--         REFERENCES Administrador (IdUsuario)
-- );

-- -- PLAYLIST
-- CREATE TABLE Playlist (
--     IdPlaylist      INT IDENTITY(1,1) NOT NULL,
--     IdUsuario       INT NOT NULL,
--     NomePlaylist    VARCHAR(150) NULL,
--     QuantSalvamento INT NULL CONSTRAINT DF_Playlist_QuantSalvamento DEFAULT 0,
--     CapaPlaylist    VARCHAR(500) NULL,

--     CONSTRAINT PK_Playlist PRIMARY KEY (IdPlaylist),
--     CONSTRAINT FK_Playlist_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE
-- );

-- -- RELAÇÃO N:N ENTRE PLAYLIST E MÚSICA
-- CREATE TABLE PlaylistMusica (
--     IdPlaylist  INT NOT NULL,
--     IdMusica    INT NOT NULL,

--     CONSTRAINT PK_PlaylistMusica PRIMARY KEY (IdPlaylist, IdMusica),
--     CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist)
--         REFERENCES Playlist (IdPlaylist)
--         ON DELETE CASCADE,
--     CONSTRAINT FK_PlaylistMusica_Musica FOREIGN KEY (IdMusica)
--         REFERENCES Musica (IdMusica)
--         ON DELETE CASCADE
-- );

-- -- FAVORITOS
-- CREATE TABLE Favorito (
--     IdFavorito  INT IDENTITY(1,1) NOT NULL,
--     IdUsuario   INT NOT NULL,
--     IdMusica    INT NOT NULL,

--     CONSTRAINT PK_Favorito PRIMARY KEY (IdFavorito),
--     CONSTRAINT UQ_Favorito_Usuario_Musica UNIQUE (IdUsuario, IdMusica),
--     CONSTRAINT FK_Favorito_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE,
--     CONSTRAINT FK_Favorito_Musica FOREIGN KEY (IdMusica)
--         REFERENCES Musica (IdMusica)
--         ON DELETE CASCADE
-- );