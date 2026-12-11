
-- -- 1. USUARIO
-- INSERT INTO Usuario (Nome, Email, Senha, Excluido)
-- VALUES
-- ('Luiz Antonio Uchoa Lacerda', 'ucheiodeamor123@email.com', '123456', 0),
-- ('Marcos Paulo da Silva Souza', 'marcoslixo123@email.com', '123456', 0),
-- ('Ana Clara Moreira Custodio', 'claramente67@email.com', '123456', 0),
-- ('Giovanna Mafra Zau', 'leiatronodevidro@email.com', '123456', 0),
-- ('Gustavo Ayres Lima', 'gugaaides@email.com', '123456', 0),
-- ('Ariana Grande Butera', 'arianagrande12@email.com', '123456', 0);
-- GO

-- -- 2. OUVINTE
-- INSERT INTO Ouvinte (IdUsuario, NomeUsuario, DataNascimento)
-- VALUES
-- (1, 'ucheio123', '2009-01-15'),
-- (2, 'macbomba', '2008-05-20'),
-- (3, 'clarinda67', '2009-03-12'),
-- (4, 'gigi123', '2008-11-08'),
-- (5, 'aides212', '2009-07-25');
-- GO

-- -- 3. ADMINISTRADOR
-- INSERT INTO Administrador (IdUsuario, NomeArtistico, BannerURL, EstiloMusical, AnoInicioCarreira, CPF)
-- VALUES
-- (6, 'Ariana Grande', 'https://exemplo.com/banner-ariana.jpg', 'POP', 2011, '321.323.543-21');
-- GO

-- -- 4. GENERO
-- INSERT INTO Genero (Nome_Genero)
-- VALUES
-- ('Rock'),
-- ('POP'),
-- ('MPB'),
-- ('Rap'),
-- ('Jazz'),
-- ('Funk'),
-- ('Indie'),
-- ('Blues'),
-- ('Sertanejo'),
-- ('Metal'),
-- ('R&B'),
-- ('Punk'),
-- ('Eletrônica'),
-- ('Reggae'),
-- ('K-pop'),
-- ('Clássica'),
-- ('Lo-fi'),
-- ('Gospel');
-- GO

-- -- 5. ALBUM E MUSICA
-- DECLARE @IdAriana INT = (
--     SELECT IdUsuario
--     FROM Usuario
--     WHERE Email = 'arianagrande12@email.com'
-- );

-- DECLARE @Album1 INT, @Album2 INT, @Album3 INT,
--         @Album4 INT, @Album5 INT, @Album6 INT;

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'Yours Truly', '2013-08-30');
-- SET @Album1 = SCOPE_IDENTITY();

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'My Everything', '2014-08-25');
-- SET @Album2 = SCOPE_IDENTITY();

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'Dangerous Woman', '2016-05-20');
-- SET @Album3 = SCOPE_IDENTITY();

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'Sweetener', '2018-08-17');
-- SET @Album4 = SCOPE_IDENTITY();

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'Thank U, Next', '2019-02-08');
-- SET @Album5 = SCOPE_IDENTITY();

-- INSERT INTO Album (IdAdministrador, Titulo, AnoLancamento)
-- VALUES (@IdAriana, 'Positions', '2020-10-30');
-- SET @Album6 = SCOPE_IDENTITY();

-- INSERT INTO Musica (IdAdministrador, IdAlbum, NomeMusica, Duracao, DataPublicacao)
-- VALUES

-- -- 1. Yours Truly
-- (@IdAriana, @Album1, 'HONEYMOON AVENUE', 340, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'BABY I', 197, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'RIGHT THERE', 247, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'TATTOOED HEART', 194, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'LOVIN'' IT', 180, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'PIANO', 234, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'DAYDREAMIN''', 211, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'THE WAY', 227, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'YOU''LL NEVER KNOW', 214, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'ALMOST IS NEVER ENOUGH', 327, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'POPULAR SONG', 200, '2013-08-30 00:00:00'),
-- (@IdAriana, @Album1, 'BETTER LEFT UNSAID', 211, '2013-08-30 00:00:00'),

-- -- 2. My Everything
-- (@IdAriana, @Album2, 'INTRO', 79, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'PROBLEM', 193, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'ONE LAST TIME', 197, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'WHY TRY', 211, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'BREAK FREE', 214, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'BEST MISTAKE', 233, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'BE MY BABY', 217, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'BREAK YOUR HEART RIGHT BACK', 253, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'LOVE ME HARDER', 236, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'JUST A LITTLE BIT OF YOUR HEART', 231, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'HANDS ON ME', 192, '2014-08-25 00:00:00'),
-- (@IdAriana, @Album2, 'MY EVERYTHING', 168, '2014-08-25 00:00:00'),

-- -- 3. Dangerous Woman
-- (@IdAriana, @Album3, 'MOONLIGHT', 202, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'DANGEROUS WOMAN', 235, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'BE ALRIGHT', 179, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'INTO YOU', 244, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'SIDE TO SIDE', 226, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'LET ME LOVE YOU', 223, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'GREEDY', 214, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'LEAVE ME LONELY', 229, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'EVERYDAY', 194, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'SOMETIMES', 226, '2016-05-20 00:00:00'),
-- (@IdAriana, @Album3, 'I DON''T CARE', 178, '2016-05-20 00:00:00'),

-- -- 4. Sweetener
-- (@IdAriana, @Album4, 'RAINDROPS (AN ANGEL CRIED)', 37, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'BLAZED', 196, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'THE LIGHT IS COMING', 228, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'R.E.M', 245, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'GOD IS A WOMAN', 197, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'SWEETENER', 208, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'SUCCESSFUL', 227, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'EVERYTIME', 172, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'BREATHIN', 198, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'NO TEARS LEFT TO CRY', 205, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'BORDERLINE', 177, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'BETTER OFF', 171, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'GOODNIGHT N GO', 189, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'PETE DAVIDSON', 73, '2018-08-17 00:00:00'),
-- (@IdAriana, @Album4, 'GET WELL SOON', 322, '2018-08-17 00:00:00'),

-- -- 5. Thank U, Next
-- (@IdAriana, @Album5, 'IMAGINE', 212, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'NEEDY', 171, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'NASA', 182, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'BLOODLINE', 216, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'FAKE SMILE', 208, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'BAD IDEA', 267, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'MAKE UP', 140, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'GHOSTIN', 271, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'IN MY HEAD', 222, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, '7 RINGS', 178, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'THANK U, NEXT', 207, '2019-02-08 00:00:00'),
-- (@IdAriana, @Album5, 'BREAK UP WITH YOUR GIRLFRIEND, I''M BORED', 190, '2019-02-08 00:00:00'),

-- -- 6. Positions
-- (@IdAriana, @Album6, 'SHUT UP', 157, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, '34+35', 173, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'MOTIVE', 167, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'JUST LIKE MAGIC', 149, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'OFF THE TABLE', 239, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'SIX THIRTY', 184, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'SAFETY NET', 208, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'MY HAIR', 158, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'NASTY', 200, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'WEST SIDE', 132, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'LOVE LANGUAGE', 179, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'POSITIONS', 172, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'OBVIOUS', 148, '2020-10-30 00:00:00'),
-- (@IdAriana, @Album6, 'POV', 201, '2020-10-30 00:00:00');
-- GO
