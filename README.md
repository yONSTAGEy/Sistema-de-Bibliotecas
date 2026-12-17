📚 Sistema de Bibliotecas

Sistema de gerenciamento de biblioteca desenvolvido em C# e .NET 9, com funcionalidades para administração de livros, exemplares, usuários e empréstimos.

O projeto utiliza uma arquitetura dividida em aplicação principal, API REST, interface Web e testes automatizados, aplicando conceitos de programação orientada a objetos, persistência de dados, autenticação e desenvolvimento Web.

🚀 Tecnologias utilizadas

C# — linguagem de programação.

.NET 9 — plataforma de desenvolvimento.

ASP.NET Core Web API — desenvolvimento da API REST.

Razor Pages — desenvolvimento da interface Web.

Entity Framework Core — mapeamento objeto-relacional (ORM).

SQLite — banco de dados.

ASP.NET Core Identity — gerenciamento de usuários e papéis.

JWT (JSON Web Token) — autenticação da API.

HTML, CSS, JavaScript e Bootstrap — desenvolvimento da interface.

Swagger — documentação e exploração dos endpoints.

xUnit — testes automatizados.

Google Books API — consulta de informações bibliográficas.

📂 Estrutura do projeto

Projeto Biblioteca/
├── Sistema Biblioteca/
│ ├── Data/
│ ├── Helpers/
│ ├── Migrations/
│ ├── Models/
│ ├── Service/
│ ├── Program.cs
│ └── Sistema Biblioteca.csproj
│
├── SistemaBiblioteca.API/
│ ├── Controllers/
│ ├── DTOs/
│ ├── Scripts/
│ ├── Program.cs
│ └── SistemaBiblioteca.API.csproj
│
├── SistemaBiblioteca.Web/
│ ├── Pages/
│ ├── Handlers/
│ ├── wwwroot/
│ ├── Program.cs
│ └── SistemaBiblioteca.Web.csproj
│
├── SistemaBiblioteca.Tests/
│ ├── EmprestimoServiceTests.cs
│ ├── LivroServiceTests.cs
│ ├── ...
│ └── SistemaBiblioteca.Tests.csproj
│
├── .gitignore
└── README.md

Descrição dos projetos

Sistema Biblioteca: aplicação original e núcleo do sistema, contendo modelos, serviços, regras de negócio, acesso ao banco de dados e migrations.

SistemaBiblioteca.API: API REST responsável por disponibilizar as funcionalidades do sistema, autenticação, autorização e comunicação com o banco de dados.

SistemaBiblioteca.Web: interface Web desenvolvida com Razor Pages, integrada à API por meio de requisições HTTP.

SistemaBiblioteca.Tests: projeto de testes automatizados para validar regras de negócio e serviços.

⚙️ Pré-requisitos

Antes de executar o projeto, instale:

.NET 9 SDK

Visual Studio Code ou Visual Studio.

Ferramenta Entity Framework Core CLI (dotnet-ef).

Para instalar a ferramenta:

dotnet tool install --global dotnet-ef

▶️ Como executar

1. Clonar o repositório

git clone https://github.com/yONSTAGEy/Sistema-de-Bibliotecas.git

Entre na pasta do projeto:

cd Sistema-de-Bibliotecas

2. Restaurar as dependências

dotnet restore

3. Configurar os segredos

A API utiliza .NET User Secrets para armazenar informações sensíveis, evitando que chaves e credenciais sejam publicadas no repositório.

Inicialize o armazenamento de segredos:

dotnet user-secrets init --project SistemaBiblioteca.API

Configure as seguintes informações:

Jwt:Key

Jwt:Issuer

Jwt:Audience

GoogleBooks:ApiKey

Exemplo:

dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_JWT" --project SistemaBiblioteca.API
dotnet user-secrets set "Jwt:Issuer" "SEU_ISSUER" --project SistemaBiblioteca.API
dotnet user-secrets set "Jwt:Audience" "SUA_AUDIENCE" --project SistemaBiblioteca.API
dotnet user-secrets set "GoogleBooks:ApiKey" "SUA_CHAVE_GOOGLE_BOOKS" --project SistemaBiblioteca.API

A chave JWT deve possuir pelo menos 32 bytes.

4. Criar ou atualizar o banco de dados

O projeto utiliza SQLite com Entity Framework Core.

Por padrão, o banco de dados é armazenado em:

Sistema Biblioteca/biblioteca.db

Para aplicar as migrations e atualizar o banco:

dotnet ef database update --project "Sistema Biblioteca" --startup-project SistemaBiblioteca.API

5. Executar a API

dotnet run --project SistemaBiblioteca.API

A API utiliza HTTPS na porta 7031 na configuração local esperada pela aplicação Web.

No ambiente de desenvolvimento, a documentação e os testes dos endpoints podem ser acessados pelo Swagger.

6. Executar a aplicação Web

Em outro terminal:

dotnet run --project SistemaBiblioteca.Web

A aplicação Web utiliza Razor Pages e se comunica com a API por meio de um HttpClient, com endereço-base configurado em https://localhost:7031/.

🧩 Funcionalidades

Cadastro, edição, consulta e remoção de livros.

Integração com Google Books para consulta de informações bibliográficas.

Gerenciamento de exemplares.

Cadastro e gerenciamento de usuários.

Autenticação com JWT e ASP.NET Core Identity.

Controle de acesso por papéis: Administrador e Cliente.

Solicitação e gerenciamento de empréstimos.

Registro de devoluções.

Cálculo de multas por atraso.

Interface Web responsiva.

Comunicação entre interface Web e API REST.

🧪 Testes automatizados

O projeto utiliza xUnit para validar regras de negócio e serviços.

Para executar os testes:

dotnet test

Último resultado da execução:

84 testes aprovados

0 testes com falha

📌 Objetivo

Este projeto faz parte do meu desenvolvimento em programação e engenharia de software com C# e .NET.

O objetivo é aplicar e aprofundar conhecimentos em programação orientada a objetos, APIs REST, persistência de dados, autenticação, testes automatizados e desenvolvimento Web, evoluindo continuamente a arquitetura e a qualidade da aplicação.

Desenvolvido por Vinicius como projeto de estudo em C# e .NET.
