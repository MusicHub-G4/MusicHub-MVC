USE MusicHub;
GO

-- 1. Adiciona a coluna OuvintesMensais (com DEFAULT 0 para não quebrar quem já está cadastrado)
IF COL_LENGTH('Administrador', 'OuvintesMensais') IS NULL
BEGIN
    ALTER TABLE Administrador
    ADD OuvintesMensais INT NOT NULL
        CONSTRAINT DF_Administrador_OuvintesMensais DEFAULT 0;
END
GO

-- 2. Cria a tabela para favoritar artistas (separada da Favorito que é só de músicas)
IF OBJECT_ID('FavoritoArtista', 'U') IS NULL
BEGIN
    CREATE TABLE FavoritoArtista (
        IdUsuario       INT NOT NULL,
        IdAdministrador INT NOT NULL,
        DataFavorito    DATETIME2 NOT NULL CONSTRAINT DF_FavoritoArtista_Data DEFAULT GETDATE(),

        CONSTRAINT PK_FavoritoArtista PRIMARY KEY (IdUsuario, IdAdministrador),
        CONSTRAINT FK_FavoritoArtista_Usuario FOREIGN KEY (IdUsuario)
            REFERENCES Usuario (IdUsuario)
            ON DELETE CASCADE,
        CONSTRAINT FK_FavoritoArtista_Administrador FOREIGN KEY (IdAdministrador)
            REFERENCES Administrador (IdUsuario)
            ON DELETE NO ACTION
    );
END
GO

-- 3. Atualiza os dados da Ariana Grande que já existe na escola (sem depender do ID fixo)
DECLARE @IdAriana INT = (SELECT IdUsuario FROM dbo.Usuario WHERE Email = 'arianagrande12@email.com');
DECLARE @IdGeneroPop INT = (SELECT IdGenero FROM dbo.Genero WHERE Nome_Genero = 'POP');

IF @IdAriana IS NOT NULL
BEGIN
    UPDATE dbo.Usuario
    SET FotoURL = '../img/Ariana Grande.jpg'
    WHERE IdUsuario = @IdAriana AND NULLIF(FotoURL, '') IS NULL;

    UPDATE dbo.Administrador
    SET OuvintesMensais = 85400000
    WHERE IdUsuario = @IdAriana;

    -- Garante o vínculo na tabela N:N AdministradorGenero
    IF @IdGeneroPop IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.AdministradorGenero WHERE IdUsuario = @IdAriana AND IdGenero = @IdGeneroPop)
    BEGIN
        INSERT INTO dbo.AdministradorGenero (IdUsuario, IdGenero)
        VALUES (@IdAriana, @IdGeneroPop);
    END
END
GO
