# Chapter API

Projeto academico - SENAI
Curso: Programador Full Stack
Disciplina: Desenvolvimento de APIs
Aluno: Samey Rangel Filippin

## Objetivo

API REST para gerenciamento de livros.

## Tecnologias

- C# e ASP.NET Core 10
- SQL Server Express
- Entity Framework Core
- Swagger
- Autenticacao JWT
- ASP.NET Core PasswordHasher

## Arquitetura

Controllers, Services, Repositories, Models, DTOs e Data.

## Funcionalidades

- GET: consultar livros.
- POST: cadastrar livros.
- PUT: atualizar livros.
- DELETE: excluir livros com autorizacao.
- POST /api/Auth/login: autenticar usuarios.

## Como executar

1. Instalar o .NET SDK 10 e o SQL Server.
2. Executar o arquivo db.sql no SSMS em uma instalacao nova.
3. Ajustar a conexao em appsettings.json, se necessario.
4. Executar os comandos abaixo no PowerShell:

    ```powershell
    dotnet restore
    dotnet user-secrets init
    $bytes = New-Object byte[] 32
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    $rng.Dispose()
    dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes))
    dotnet run -- --Chapter:ProtegerSenhaTeste=true
    ```

5. Informar a senha ficticia 1234 quando solicitada.
6. Executar dotnet run.
7. Acessar http://localhost:5105/swagger

## Usuario de demonstracao

Email: email@sp.br
Senha: 1234

Credenciais exclusivamente para testes locais.

## Seguranca

- Senhas armazenadas por hash.
- Tokens JWT com validade de uma hora.
- Exclusao protegida por politica de autorizacao.
- Chave criptografica mantida fora do repositorio.
- Validacao dos dados recebidos.
- Tratamento centralizado de excecoes.

Projeto destinado ao aprendizado e demonstracao local,
sem configuracao de seguranca para producao.

