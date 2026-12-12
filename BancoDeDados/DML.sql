
-- 1. USUARIO
INSERT INTO Usuario (Nome, Email, Senha, Excluido)
VALUES
('Luiz Antonio Uchoa Lacerda', 'ucheiodeamor123@email.com', '123456', 0),
('Marcos Paulo da Silva Souza', 'marcoslixo123@email.com', '123456', 0),
('Ana Clara Moreira Custodio', 'claramente67@email.com', '123456', 0),
('Giovanna Mafra Zau', 'leiatronodevidro@email.com', '123456', 0),
('Gustavo Ayres Lima', 'gugaaides@email.com', '123456', 0);
GO

-- 2. OUVINTE
INSERT INTO Ouvinte (IdUsuario, NomeUsuario, DataNascimento)
VALUES
(1, 'ucheio123', '2009-01-15'),
(2, 'macbomba', '2008-05-20'),
(3, 'clarinda67', '2009-03-12'),
(4, 'gigi123', '2008-11-08'),
(5, 'aides212', '2009-07-25');
GO

-- 3. ADMINISTRADOR: artistas exibidos na Home
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Artistas TABLE (
    Nome VARCHAR(150) NOT NULL,
    NomeArtistico VARCHAR(150) NOT NULL,
    Email VARCHAR(255) PRIMARY KEY,
    FotoURL VARCHAR(500) NOT NULL,
    EstiloMusical VARCHAR(100) NOT NULL,
    AnoInicioCarreira INT NOT NULL,
    CPF VARCHAR(14) NOT NULL
);

-- CPFs fictícios para os dados de demonstração.
INSERT INTO @Artistas (Nome, NomeArtistico, Email, FotoURL, EstiloMusical, AnoInicioCarreira, CPF)
VALUES
('Ariana Grande Butera', 'Ariana Grande', 'arianagrande12@email.com', '/img/@whosgalleta%20%E2%99%A1.jpg', 'POP', 2011, '321.323.543-21'),
('Henrique e Juliano', 'Henrique e Juliano', 'henriqueejuliano@musichub.example', '/img/henriqueEJuliano.png', 'Sertanejo', 2008, '000.000.001-01'),
('Grupo Menos é Mais', 'Grupo Menos é Mais', 'menosemais@musichub.example', '/img/menosEmais.png', 'Pagode', 2017, '000.000.001-02'),
('Jorge & Matheus', 'Jorge & Matheus', 'jorgeematheus@musichub.example', '/img/jorgeEMatheus.png', 'Sertanejo', 2005, '000.000.001-03'),
('Anitta', 'Anitta', 'anitta@musichub.example', '/img/anitta.png', 'Funk', 2010, '000.000.001-04'),
('Bad Bunny', 'Bad Bunny', 'badbunny@musichub.example', '/img/Bad%20Bunny.jpg', 'Reggaeton', 2013, '000.000.001-05'),
('The Weeknd', 'The Weeknd', 'theweeknd@musichub.example', '/img/carrossel6.png', 'R&B', 2009, '000.000.001-06'),
('Olivia Rodrigo', 'Olivia Rodrigo', 'oliviarodrigo@musichub.example', '/img/carrossel1.png', 'POP', 2021, '000.000.001-07'),
('Rita Lee', 'Rita Lee', 'ritalee@musichub.example', '/img/Rita%20Lee%20-%20Rita%20Lee.jpg', 'Rock', 1966, '000.000.001-08'),
('Måneskin', 'Måneskin', 'maneskin@musichub.example', '/img/M%C3%85NESKIN.jpg', 'Rock', 2016, '000.000.001-09'),
('Kendrick Lamar', 'Kendrick Lamar', 'kendricklamar@musichub.example', '/img/kdot.jpg', 'Rap', 2003, '000.000.001-10'),
('Veigh', 'Veigh', 'veigh@musichub.example', '/img/pesam.jpg', 'Rap', 2018, '000.000.001-11'),
('Rihanna', 'Rihanna', 'rihanna@musichub.example', '/img/Rihanna.jpg', 'POP', 2003, '000.000.001-12'),
('Chico Buarque', 'Chico Buarque', 'chicobuarque@musichub.example', '/img/Chico-Buarque.jpg', 'MPB', 1964, '000.000.001-13'),
('Queen', 'Queen', 'queen@musichub.example', '/img/Queen.jpg', 'Rock', 1970, '000.000.001-14'),
('Guns N'' Roses', 'Guns N'' Roses', 'gunsnroses@musichub.example', '/img/718253840624524817.jpg', 'Rock', 1985, '000.000.001-15');

INSERT INTO Usuario (Nome, Email, Senha, FotoURL, Excluido)
SELECT a.Nome, a.Email, '123456', a.FotoURL, 0
FROM @Artistas a
WHERE NOT EXISTS (SELECT 1 FROM Usuario u WHERE u.Email = a.Email);

-- Converte a foto padrão da Ariana usada nas instalações anteriores.
UPDATE u
SET FotoURL = a.FotoURL
FROM Usuario u
JOIN @Artistas a ON a.Email = u.Email
WHERE u.Email = 'arianagrande12@email.com'
  AND (NULLIF(u.FotoURL, '') IS NULL OR u.FotoURL = '../img/Ariana Grande.jpg');

INSERT INTO Administrador (IdUsuario, NomeArtistico, BannerURL, EstiloMusical, AnoInicioCarreira, CPF)
SELECT u.IdUsuario, a.NomeArtistico, a.FotoURL, a.EstiloMusical, a.AnoInicioCarreira, a.CPF
FROM @Artistas a
JOIN Usuario u ON u.Email = a.Email
WHERE NOT EXISTS (SELECT 1 FROM Administrador adm WHERE adm.IdUsuario = u.IdUsuario);

COMMIT TRANSACTION;
GO

-- 4. GENERO
INSERT INTO Genero (Nome_Genero)
VALUES
('Rock'),
('POP'),
('MPB'),
('Rap'),
('Jazz'),
('Funk'),
('Indie'),
('Blues'),
('Sertanejo'),
('Metal'),
('R&B'),
('Punk'),
('Eletrônica'),
('Reggae'),
('K-pop'),
('Clássica'),
('Lo-fi'),
('Gospel');
GO

-- 5. ALBUM E MUSICA
DECLARE @IdAriana INT = (
    SELECT IdUsuario
    FROM Usuario
    WHERE Email = 'arianagrande12@email.com'
);

DECLARE @Album1 INT, @Album2 INT, @Album3 INT,
        @Album4 INT, @Album5 INT, @Album6 INT;

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'Yours Truly', '2013-08-30');
SET @Album1 = SCOPE_IDENTITY();

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'My Everything', '2014-08-25');
SET @Album2 = SCOPE_IDENTITY();

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'Dangerous Woman', '2016-05-20');
SET @Album3 = SCOPE_IDENTITY();

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'Sweetener', '2018-08-17');
SET @Album4 = SCOPE_IDENTITY();

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'Thank U, Next', '2019-02-08');
SET @Album5 = SCOPE_IDENTITY();

INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
VALUES (@IdAriana, 'Positions', '2020-10-30');
SET @Album6 = SCOPE_IDENTITY();

INSERT INTO Musica (IdAdministrador, IdAlbum, NomeMusica, Duracao, DataPublicacao)
VALUES

-- 1. Yours Truly
(@IdAriana, @Album1, 'HONEYMOON AVENUE', 340, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'BABY I', 197, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'RIGHT THERE', 247, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'TATTOOED HEART', 194, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'LOVIN'' IT', 180, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'PIANO', 234, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'DAYDREAMIN''', 211, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'THE WAY', 227, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'YOU''LL NEVER KNOW', 214, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'ALMOST IS NEVER ENOUGH', 327, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'POPULAR SONG', 200, '2013-08-30 00:00:00'),
(@IdAriana, @Album1, 'BETTER LEFT UNSAID', 211, '2013-08-30 00:00:00'),

-- 2. My Everything
(@IdAriana, @Album2, 'INTRO', 79, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'PROBLEM', 193, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'ONE LAST TIME', 197, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'WHY TRY', 211, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'BREAK FREE', 214, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'BEST MISTAKE', 233, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'BE MY BABY', 217, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'BREAK YOUR HEART RIGHT BACK', 253, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'LOVE ME HARDER', 236, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'JUST A LITTLE BIT OF YOUR HEART', 231, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'HANDS ON ME', 192, '2014-08-25 00:00:00'),
(@IdAriana, @Album2, 'MY EVERYTHING', 168, '2014-08-25 00:00:00'),

-- 3. Dangerous Woman
(@IdAriana, @Album3, 'MOONLIGHT', 202, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'DANGEROUS WOMAN', 235, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'BE ALRIGHT', 179, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'INTO YOU', 244, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'SIDE TO SIDE', 226, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'LET ME LOVE YOU', 223, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'GREEDY', 214, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'LEAVE ME LONELY', 229, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'EVERYDAY', 194, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'SOMETIMES', 226, '2016-05-20 00:00:00'),
(@IdAriana, @Album3, 'I DON''T CARE', 178, '2016-05-20 00:00:00'),

-- 4. Sweetener
(@IdAriana, @Album4, 'RAINDROPS (AN ANGEL CRIED)', 37, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'BLAZED', 196, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'THE LIGHT IS COMING', 228, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'R.E.M', 245, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'GOD IS A WOMAN', 197, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'SWEETENER', 208, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'SUCCESSFUL', 227, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'EVERYTIME', 172, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'BREATHIN', 198, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'NO TEARS LEFT TO CRY', 205, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'BORDERLINE', 177, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'BETTER OFF', 171, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'GOODNIGHT N GO', 189, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'PETE DAVIDSON', 73, '2018-08-17 00:00:00'),
(@IdAriana, @Album4, 'GET WELL SOON', 322, '2018-08-17 00:00:00'),

-- 5. Thank U, Next
(@IdAriana, @Album5, 'IMAGINE', 212, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'NEEDY', 171, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'NASA', 182, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'BLOODLINE', 216, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'FAKE SMILE', 208, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'BAD IDEA', 267, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'MAKE UP', 140, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'GHOSTIN', 271, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'IN MY HEAD', 222, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, '7 RINGS', 178, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'THANK U, NEXT', 207, '2019-02-08 00:00:00'),
(@IdAriana, @Album5, 'BREAK UP WITH YOUR GIRLFRIEND, I''M BORED', 190, '2019-02-08 00:00:00'),

-- 6. Positions
(@IdAriana, @Album6, 'SHUT UP', 157, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, '34+35', 173, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'MOTIVE', 167, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'JUST LIKE MAGIC', 149, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'OFF THE TABLE', 239, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'SIX THIRTY', 184, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'SAFETY NET', 208, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'MY HAIR', 158, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'NASTY', 200, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'WEST SIDE', 132, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'LOVE LANGUAGE', 179, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'POSITIONS', 172, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'OBVIOUS', 148, '2020-10-30 00:00:00'),
(@IdAriana, @Album6, 'POV', 201, '2020-10-30 00:00:00');
GO

-- 6. CATÁLOGO DA HOME: álbuns, músicas e playlists
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Artistas necessários para os créditos das obras. Os CPFs são de demonstração.
DECLARE @ArtistasCatalogo TABLE (
    Email VARCHAR(255) PRIMARY KEY,
    NomeArtistico VARCHAR(150) NOT NULL,
    EstiloMusical VARCHAR(100) NOT NULL,
    AnoInicioCarreira INT NOT NULL,
    CPF VARCHAR(14) NOT NULL,
    FotoURL VARCHAR(500) NOT NULL
);

INSERT INTO @ArtistasCatalogo (Email, NomeArtistico, EstiloMusical, AnoInicioCarreira, CPF, FotoURL)
VALUES
('bts@musichub.example', 'BTS', 'K-pop', 2013, '000.000.001-16', '/img/artistas/bts.jpg'),
('sza@musichub.example', 'SZA', 'R&B', 2011, '000.000.001-17', '/img/artistas/sza.jpg'),
('oliviadean@musichub.example', 'Olivia Dean', 'POP', 2017, '000.000.001-18', '/img/artistas/oliviadean.jpg'),
('michaeljackson@musichub.example', 'Michael Jackson', 'POP', 1964, '000.000.001-19', '/img/artistas/michaeljackson.jpg'),
('pesoplumaetitodoublep@musichub.example', 'Peso Pluma & Tito Double P', 'Corridos', 2025, '000.000.001-20', '/img/artistas/pesoplumaetitodoublep.png'),
('taylorswift@musichub.example', 'Taylor Swift', 'POP', 2004, '000.000.001-21', '/img/artistas/taylorswift.jpg'),
('sombr@musichub.example', 'sombr', 'Indie', 2021, '000.000.001-22', '/img/artistas/sombr.jpg'),
('noahkahan@musichub.example', 'Noah Kahan', 'Indie', 2017, '000.000.001-23', '/img/artistas/noahkahan.jpg'),
('djo@musichub.example', 'Djo', 'Indie', 2019, '000.000.001-24', '/img/artistas/djo.jpg'),
('dominicfike@musichub.example', 'Dominic Fike', 'Indie', 2017, '000.000.001-25', '/img/artistas/dominicfike.jpg'),
('biebereminaj@musichub.example', 'Justin Bieber & Nicki Minaj', 'POP', 2012, '000.000.001-26', '/img/artistas/biebereminaj.jpg'),
('googoodolls@musichub.example', 'The Goo Goo Dolls', 'Rock', 1986, '000.000.001-27', '/img/artistas/googoodolls.jpg');

INSERT INTO Usuario (Nome, Email, Senha, FotoURL, Excluido)
SELECT a.NomeArtistico, a.Email, '123456', a.FotoURL, 0
FROM @ArtistasCatalogo a
WHERE NOT EXISTS (SELECT 1 FROM Usuario u WHERE u.Email = a.Email);

-- Preenche as fotos dos artistas já cadastrados que ainda usam a imagem padrão.
UPDATE u
SET FotoURL = a.FotoURL
FROM Usuario u
JOIN @ArtistasCatalogo a ON a.Email = u.Email
WHERE NULLIF(u.FotoURL, '') IS NULL OR u.FotoURL = '/img/foto-perfil.jpg';

INSERT INTO Administrador (IdUsuario, NomeArtistico, BannerURL, EstiloMusical, AnoInicioCarreira, CPF)
SELECT u.IdUsuario, a.NomeArtistico, '/img/foto-perfil.jpg', a.EstiloMusical, a.AnoInicioCarreira, a.CPF
FROM @ArtistasCatalogo a
JOIN Usuario u ON u.Email = a.Email
WHERE NOT EXISTS (SELECT 1 FROM Administrador adm WHERE adm.IdUsuario = u.IdUsuario);

-- Álbuns em destaque na Home.
DECLARE @AlbunsHome TABLE (
    EmailArtista VARCHAR(255) NOT NULL,
    Titulo VARCHAR(200) NOT NULL,
    FotoCapa VARCHAR(500) NULL,
    AnoLancamento DATE NULL,
    PRIMARY KEY (EmailArtista, Titulo)
);

INSERT INTO @AlbunsHome (EmailArtista, Titulo, FotoCapa, AnoLancamento)
VALUES
('badbunny@musichub.example', 'DeBÍ TiRAR MáS FOToS', '/img/Eu%20deveria%20ter%20tirado%20mais%20fotos.jpg', '2025-01-05'),
('bts@musichub.example', 'ARIRANG', '/img/arirang.jpg', '2026-03-20'),
('sza@musichub.example', 'SOS', '/img/SOS%20%C3%81lbum.jpg', '2022-12-09'),
('oliviadean@musichub.example', 'The Art of Loving', '/img/A%20arte%20de%20amar%20%E2%80%94%20Olivia%20Dean.jpg', '2025-09-26'),
('badbunny@musichub.example', 'Un Verano Sin Ti', '/img/Um%20Ver%C3%A3o%20Sem%20Voc%C3%AA%20-%20Bad%20Bunny.jpg', '2022-05-06'),
('michaeljackson@musichub.example', 'Thriller', '/img/thriller.jpg', '1982-11-30'),
('pesoplumaetitodoublep@musichub.example', 'DINASTÍA', '/img/DINAST%C3%8DA_%20Peso%20Pluma%20%26%20Tito%20Double%20P%20%28Portada%20del%20%C3%A1lbum%29.jpg', '2025-12-25'),
('taylorswift@musichub.example', 'The Life of a Showgirl', '/img/taylor%20swift%20_%20the%20life%20of%20a%20showgirl.jpg', '2025-10-03'),
('sombr@musichub.example', 'I Barely Know Her', '/img/Sombr%20album%20cover_%20I%20barely%20know%20her_.jpg', '2025-08-22'),
('noahkahan@musichub.example', 'The Great Divide', NULL, '2026-04-24');

-- Capas das faixas cujo álbum ainda não estava no catálogo em destaque.
INSERT INTO @AlbunsHome (EmailArtista, Titulo, FotoCapa)
VALUES
('djo@musichub.example', 'DECIDE', '/img/EOB-Djo.jpg'),
('dominicfike@musichub.example', 'Don''t Forget About Me, Demos', '/img/Boneca.jpg'),
('biebereminaj@musichub.example', 'Believe', '/img/Beauty%20And%20A%20Beat.jpg'),
('googoodolls@musichub.example', 'Dizzy Up the Girl', '/img/Iris.jpg');

INSERT INTO Album (IdAdministrador, Titulo, FotoCapa, AnoLancamento)
SELECT a.IdUsuario, origem.Titulo, origem.FotoCapa, origem.AnoLancamento
FROM @AlbunsHome origem
JOIN Usuario u ON u.Email = origem.EmailArtista
JOIN Administrador a ON a.IdUsuario = u.IdUsuario
WHERE NOT EXISTS (
    SELECT 1 FROM Album album
    WHERE album.IdAdministrador = a.IdUsuario AND album.Titulo = origem.Titulo
);

-- Músicas em destaque. A capa da faixa vem do álbum associado.
INSERT INTO Musica (IdAdministrador, IdAlbum, NomeMusica)
SELECT a.IdUsuario, album.IdAlbum, origem.NomeMusica
FROM (VALUES
('djo@musichub.example', 'DECIDE', 'End of Beginning'),
('dominicfike@musichub.example', 'Don''t Forget About Me, Demos', 'Babydoll'),
('sombr@musichub.example', 'I Barely Know Her', 'back to friends'),
('biebereminaj@musichub.example', 'Believe', 'Beauty And A Beat'),
('bts@musichub.example', 'ARIRANG', 'SWIM'),
('oliviadean@musichub.example', 'The Art of Loving', 'Man I Need'),
('taylorswift@musichub.example', 'The Life of a Showgirl', 'The Fate of Ophelia'),
('badbunny@musichub.example', 'DeBÍ TiRAR MáS FOToS', 'DtMF'),
('michaeljackson@musichub.example', 'Thriller', 'Billie Jean'),
('googoodolls@musichub.example', 'Dizzy Up the Girl', 'Iris')
) origem (EmailArtista, TituloAlbum, NomeMusica)
JOIN Usuario u ON u.Email = origem.EmailArtista
JOIN Administrador a ON a.IdUsuario = u.IdUsuario
JOIN Album album ON album.IdAdministrador = a.IdUsuario AND album.Titulo = origem.TituloAlbum
WHERE NOT EXISTS (
    SELECT 1 FROM Musica m
    WHERE m.IdAdministrador = a.IdUsuario AND m.IdAlbum = album.IdAlbum AND m.NomeMusica = origem.NomeMusica
);

-- Playlists editoriais do MusicHub.
DECLARE @EmailCuradoria VARCHAR(255) = 'curadoria@musichub.example';

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE Email = @EmailCuradoria)
BEGIN
    INSERT INTO Usuario (Nome, Email, Senha, Excluido)
    VALUES ('MusicHub', @EmailCuradoria, CONVERT(VARCHAR(36), NEWID()), 0);
END

DECLARE @IdCuradoria INT = (SELECT IdUsuario FROM Usuario WHERE Email = @EmailCuradoria);

INSERT INTO Playlist (IdUsuario, NomePlaylist, CapaPlaylist)
SELECT @IdCuradoria, origem.NomePlaylist, origem.CapaPlaylist
FROM (VALUES
('Rock Classics', '/img/Grunge%20Albuns%2090%27s.jpg'),
('Back in Black', '/img/Back%20in%20black.jpg'),
('Gym Hits', '/img/CapaGym.jpg'),
('Latinos', '/img/Reggaton.jpg'),
('Rock Party', '/img/Para%20a%20Batalha.jpg'),
('Made In Brazil', '/img/MadeINBrazil.jpg'),
('Pop Hits', '/img/PopHits.jpg'),
('Old Hits', '/img/PlaylistAntiga.jpg'),
('Classic Punk', '/img/Grunge%20punk.jpg'),
('A Night at the Opera', '/img/Queen_%20A%20Night%20At%20The%20Opera.jpg')
) origem (NomePlaylist, CapaPlaylist)
WHERE NOT EXISTS (
    SELECT 1 FROM Playlist p
    WHERE p.IdUsuario = @IdCuradoria AND p.NomePlaylist = origem.NomePlaylist
);

-- Faixas das três playlists fixas da biblioteca.
INSERT INTO PlaylistMusica (IdPlaylist, IdMusica)
SELECT DISTINCT p.IdPlaylist, m.IdMusica
FROM (VALUES
('Rock Classics', 'googoodolls@musichub.example', 'Iris'),
('Rock Classics', 'djo@musichub.example', 'End of Beginning'),
('Pop Hits', 'taylorswift@musichub.example', 'The Fate of Ophelia'),
('Pop Hits', 'oliviadean@musichub.example', 'Man I Need'),
('Pop Hits', 'bts@musichub.example', 'SWIM'),
('Old Hits', 'michaeljackson@musichub.example', 'Billie Jean'),
('Old Hits', 'biebereminaj@musichub.example', 'Beauty And A Beat')
) origem (NomePlaylist, EmailArtista, NomeMusica)
JOIN Playlist p ON p.IdUsuario = @IdCuradoria AND p.NomePlaylist = origem.NomePlaylist
JOIN Usuario u ON u.Email = origem.EmailArtista
JOIN Musica m ON m.IdAdministrador = u.IdUsuario AND m.NomeMusica = origem.NomeMusica
WHERE NOT EXISTS (
    SELECT 1 FROM PlaylistMusica pm
    WHERE pm.IdPlaylist = p.IdPlaylist AND pm.IdMusica = m.IdMusica
);

COMMIT TRANSACTION;
GO
