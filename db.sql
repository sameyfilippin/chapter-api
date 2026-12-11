-- Script para banco de dados local de demonstracao.
-- Executar somente em uma instalacao nova do Chapter.

CREATE DATABASE Chapter;
GO

USE Chapter;
GO

CREATE TABLE Livros (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT,
    Disponivel BIT
);
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo A', 120, 1), ('Titulo B', 220, 0);
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL
);
GO

-- Credencial ficticia fornecida pelo professor.
-- Converter em hash antes de iniciar a API.
INSERT INTO Usuarios (Email, Senha)
VALUES ('email@sp.br', '1234');
GO
