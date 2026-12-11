-- USE MusicHub;
-- GO

-- ALTER TABLE Administrador
-- ADD OuvintesMensais INT NOT NULL
--     CONSTRAINT DF_Administrador_OuvintesMensais DEFAULT 0;
-- GO

-- -- Tabela para o botão de favoritar/seguir artistas funcionar no banco
-- CREATE TABLE FavoritoArtista (
--     IdUsuario       INT NOT NULL,
--     IdAdministrador INT NOT NULL,
--     DataFavorito    DATETIME2 NOT NULL CONSTRAINT DF_FavoritoArtista_Data DEFAULT GETDATE(),

--     CONSTRAINT PK_FavoritoArtista PRIMARY KEY (IdUsuario, IdAdministrador),
--     CONSTRAINT FK_FavoritoArtista_Usuario FOREIGN KEY (IdUsuario)
--         REFERENCES Usuario (IdUsuario)
--         ON DELETE CASCADE,
--     CONSTRAINT FK_FavoritoArtista_Administrador FOREIGN KEY (IdAdministrador)
--         REFERENCES Administrador (IdUsuario)
--         ON DELETE NO ACTION
-- );
-- GO