# BibliotecaApi

API REST para gerenciamento de uma biblioteca: cadastro de livros e usuários, empréstimos com prazo de devolução e devolução com aviso de atraso.

Projeto desenvolvido com **ASP.NET Core**, **Entity Framework Core** e **SQL Server**, organizado em **Arquitetura Limpa** com o **padrão Repository**.

## Funcionalidades

- Cadastrar, consultar (todos e um) e remover livros
- Validação dos dados de entrada (título, autor, ISBN e ano de publicação)
- Cadastrar usuários
- Registrar empréstimos, com data de empréstimo automática e data de devolução prevista
- Devolver livros, com mensagem informando os dias de atraso ou que a devolução foi feita em dia

## Tecnologias

- .NET 10 / ASP.NET Core (Controllers)
- Entity Framework Core com SQL Server
- Data Annotations para validação
- Scalar / OpenAPI para documentação da API

## Arquitetura

O projeto segue a Arquitetura Limpa: as dependências sempre apontam **para dentro**, e o Domain não conhece nenhuma outra camada.

```
API  ──►  Application  ──►  Domain
  └────►  Infrastructure ──►  Domain
```

| Projeto | Responsabilidade |
|---|---|
| `BibliotecaApi.Domain` | Entidades (`Livro`, `Usuario`, `Emprestimo`) e interfaces dos repositórios |
| `BibliotecaApi.Application` | Models de entrada e saída, regras de negócio (services) e o `Result` usado para sinalizar erros |
| `BibliotecaApi.Infrastructure` | `LivrosDbContext`, implementação dos repositórios, migrations e acesso ao SQL Server |
| `BibliotecaApi` (API) | Controllers, tradução de `Result` para status HTTP e `Program.cs` |

### Estrutura de pastas

```
BibliotecaApi.sln
├── BibliotecaApi/                      # API
│   ├── Controllers/
│   ├── Extensions/
│   ├── appsettings.example.json
│   └── Program.cs
├── BibliotecaApi.Application/
│   ├── Common/                         # Result e TipoDeErro
│   ├── Models/                         # InputModels e ViewModels
│   ├── Services/
│   └── DependencyInjection.cs
├── BibliotecaApi.Domain/
│   ├── Entities/
│   └── Repositories/                   # Interfaces
└── BibliotecaApi.Infrastructure/
    ├── Migrations/
    ├── Persistence/                    # DbContext
    ├── Repositories/                   # Implementações
    └── DependencyInjection.cs
```

## Como executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express ou uma instância completa)
- Ferramenta do EF Core, caso use a linha de comando:

```bash
dotnet tool install --global dotnet-ef
```

### Passo a passo

1. Clone o repositório:

```bash
git clone https://github.com/duragval/<nome-do-repositorio>.git
cd <nome-do-repositorio>
```

2. Crie o arquivo de configuração a partir do exemplo:

```bash
cp BibliotecaApi/appsettings.example.json BibliotecaApi/appsettings.json
```

No Windows (PowerShell): `Copy-Item BibliotecaApi/appsettings.example.json BibliotecaApi/appsettings.json`

3. Abra o `appsettings.json` e ajuste a connection string para o seu SQL Server:

```json
"ConnectionStrings": {
  "LivrosConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BibliotecaApiDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

4. Crie o banco de dados aplicando as migrations.

Pela linha de comando:

```bash
dotnet ef database update --project BibliotecaApi.Infrastructure --startup-project BibliotecaApi
```

Ou, no Visual Studio, pelo Package Manager Console (Default project: `BibliotecaApi.Infrastructure`, Startup project: `BibliotecaApi`):

```
Update-Database
```

5. Execute a API:

```bash
dotnet run --project BibliotecaApi
```

O console mostra a URL em que a API está disponível. Em ambiente de desenvolvimento, a documentação interativa fica em `/scalar/v1` e o documento OpenAPI em `/openapi/v1.json`.

## Endpoints

### Livros

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| `POST` | `/api/livros` | Cadastra um livro | `201`, `400`, `409` |
| `GET` | `/api/livros` | Lista todos os livros | `200` |
| `GET` | `/api/livros/{id}` | Consulta um livro | `200`, `404` |
| `DELETE` | `/api/livros/{id}` | Remove um livro | `204`, `404` |

### Usuários

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| `POST` | `/api/usuarios` | Cadastra um usuário | `201`, `400`, `409` |
| `GET` | `/api/usuarios/{id}` | Consulta um usuário | `200`, `404` |

### Empréstimos

| Método | Rota | Descrição | Respostas |
|---|---|---|---|
| `POST` | `/api/emprestimos` | Registra um empréstimo | `201`, `400`, `404`, `409` |
| `GET` | `/api/emprestimos/{id}` | Consulta um empréstimo | `200`, `404` |
| `PUT` | `/api/emprestimos/{id}/devolucao` | Devolve o livro | `200`, `404`, `409` |

## Exemplos de uso

Cadastrar um livro:

```bash
curl -X POST http://localhost:5000/api/livros \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Clean Code","autor":"Robert C. Martin","isbn":"9780132350884","anoPublicacao":2008}'
```

Cadastrar um usuário:

```bash
curl -X POST http://localhost:5000/api/usuarios \
  -H "Content-Type: application/json" \
  -d '{"nome":"Maria","email":"maria@email.com"}'
```

Registrar um empréstimo:

```bash
curl -X POST http://localhost:5000/api/emprestimos \
  -H "Content-Type: application/json" \
  -d '{"idUsuario":1,"idLivro":1}'
```

Devolver o livro:

```bash
curl -X PUT http://localhost:5000/api/emprestimos/1/devolucao
```

Resposta da devolução:

```json
{
  "mensagem": "Livro devolvido em dia.",
  "diasAtraso": 0,
  "dataDevolucao": "2026-12-29T14:30:00"
}
```

> Troque a porta `5000` pela porta exibida no console ao executar a API.

## Regras de negócio

**Livro**

- Título obrigatório, com até 200 caracteres
- Autor obrigatório, com até 150 caracteres
- ISBN obrigatório, com 10 ou 13 dígitos (apenas números) e único no sistema
- Ano de publicação entre 1450 e o ano atual

**Usuário**

- Nome obrigatório, com até 150 caracteres
- E-mail obrigatório, em formato válido e único no sistema

**Empréstimo**

- O usuário e o livro precisam existir
- Um livro que já está emprestado não pode ser emprestado novamente
- A data de empréstimo é a data e hora do cadastro
- O prazo de devolução é de 7 dias após o empréstimo
- Ao devolver, a API informa os dias de atraso ou que a devolução foi feita em dia
- Um empréstimo não pode ser devolvido duas vezes

## Autor

Desenvolvido por Varlei ([@varleiolv](https://github.com/varleiolv)).
