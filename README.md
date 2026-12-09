# Cadastro de Pessoas — API REST

API REST desenvolvida em C# com ASP.NET Core para gerenciamento de cadastro de pessoas, contemplando as operações de criação, consulta, atualização e exclusão de registros (CRUD).

O projeto foi desenvolvido com finalidade educacional, com foco no aprendizado de desenvolvimento backend, programação orientada a objetos, arquitetura em camadas, integração com banco de dados relacional e boas práticas de desenvolvimento de software.

## Tecnologias utilizadas

- C#
- .NET / ASP.NET Core
- SQL Server
- Dapper
- Microsoft.Data.SqlClient
- Swagger / OpenAPI
- Visual Studio
- Git e GitHub

## Arquitetura do projeto

A aplicação utiliza uma arquitetura em camadas inspirada nos princípios do Domain-Driven Design (DDD), buscando a separação de responsabilidades, o baixo acoplamento e a facilidade de manutenção.

```text
CadastroPessoas/
├── CadastroPessoas.API/
│   ├── Controllers/
│   │   └── PessoaController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── CadastroPessoas.Application/
│   ├── Interfaces/
│   │   └── IPessoaService.cs
│   └── Services/
│       └── PessoaService.cs
│
├── CadastroPessoas.Domain/
│   ├── Entities/
│   │   └── Pessoa.cs
│   └── Interfaces/
│       └── IPessoaRepository.cs
│
├── CadastroPessoas.Infrastructure/
│   └── Repositories/
│       └── PessoaRepository.cs
│
└── CadastroPessoas.slnx
```

### Responsabilidades das camadas

| Camada | Responsabilidade |
|---|---|
| API | Recebimento das requisições HTTP, gerenciamento dos endpoints e retorno das respostas. |
| Application | Coordenação das operações e aplicação das regras de negócio. |
| Domain | Definição das entidades e contratos de acesso aos dados. |
| Infrastructure | Comunicação com o SQL Server e execução das operações de persistência utilizando Dapper. |

## Fluxo de uma requisição

```mermaid
flowchart TD
    A[Cliente / Swagger] --> B[PessoaController]
    B --> C[PessoaService]
    C --> D[PessoaRepository]
    D --> E[(SQL Server)]
    E --> D
    D --> C
    C --> B
    B --> A
```

## Funcionalidades

- Cadastro de pessoas.
- Listagem de todas as pessoas cadastradas.
- Consulta individual por ID.
- Atualização de registros.
- Exclusão de registros.
- Validação dos dados recebidos.
- Tratamento de exceções de validação.
- Documentação e testes manuais dos endpoints pelo Swagger.

## Endpoints

| Método HTTP | Endpoint | Descrição |
|---|---|---|
| GET | `/api/pessoas` | Lista todas as pessoas. |
| GET | `/api/pessoas/{id}` | Busca uma pessoa pelo ID. |
| POST | `/api/pessoas` | Cadastra uma nova pessoa. |
| PUT | `/api/pessoas/{id}` | Atualiza uma pessoa existente. |
| DELETE | `/api/pessoas/{id}` | Exclui uma pessoa. |

## Regras de negócio

| Regra | Descrição |
|---|---|
| RN01 | O nome da pessoa é obrigatório. |
| RN02 | O nome não pode ultrapassar 255 caracteres. |
| RN03 | O telefone é opcional. |
| RN04 | O telefone não pode ultrapassar 14 caracteres. |
| RN05 | O ID é gerado automaticamente pelo banco de dados. |
| RN06 | A atualização e a exclusão de registros inexistentes retornam HTTP 404. |
| RN07 | O ID informado no corpo da requisição de atualização deve corresponder ao ID informado na URL. |

## Códigos de resposta HTTP

| Código | Status | Descrição |
|---|---|---|
| 200 | OK | Consulta realizada com sucesso. |
| 201 | Created | Registro criado com sucesso. |
| 204 | No Content | Atualização ou exclusão realizada com sucesso. |
| 400 | Bad Request | Dados inválidos ou inconsistentes. |
| 404 | Not Found | Registro não encontrado. |

## Banco de dados

A aplicação utiliza o SQL Server como banco de dados relacional e o Dapper para execução de consultas SQL parametrizadas e mapeamento dos resultados para objetos C#.

### Estrutura da tabela

| Coluna | Tipo | Restrições |
|---|---|---|
| ID | INT | PRIMARY KEY, IDENTITY |
| Nome | VARCHAR(255) | NOT NULL |
| Telefone | VARCHAR(14) | NULL |

### Script de criação

Execute o seguinte script no SQL Server Management Studio:

```sql
CREATE DATABASE CadastroPessoasDb;
GO

USE CadastroPessoasDb;
GO

CREATE TABLE Pessoas (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(255) NOT NULL,
    Telefone VARCHAR(14) NULL
);
GO
```

## Como executar o projeto

### Pré-requisitos

- SDK do .NET compatível com os projetos da Solution.
- Visual Studio.
- SQL Server.
- SQL Server Management Studio.
- Git.

### 1. Clonar o repositório

```bash
git clone https://github.com/Luanaabrantes/cadastro-pessoas-api.git
```

### 2. Acessar o diretório do projeto

```bash
cd cadastro-pessoas-api
```

### 3. Configurar o banco de dados

Execute o script SQL apresentado na seção anterior.

No arquivo `appsettings.json`, localizado no projeto `CadastroPessoas.API`, configure a string de conexão conforme sua instância do SQL Server.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CadastroPessoasDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

A configuração apresentada utiliza autenticação do Windows e destina-se ao ambiente de desenvolvimento local.

### 4. Restaurar as dependências

```bash
dotnet restore
```

### 5. Compilar a aplicação

```bash
dotnet build
```

### 6. Executar a API

```bash
dotnet run --project CadastroPessoas.API
```

Também é possível abrir a Solution no Visual Studio, definir `CadastroPessoas.API` como projeto de inicialização e pressionar F5.

### 7. Acessar o Swagger

Com a aplicação em execução no ambiente de desenvolvimento, acesse:

```text
https://localhost:7021/swagger/index.html
```

A porta poderá variar conforme as configurações locais. Consulte o endereço apresentado no console da aplicação.

## Exemplos de requisições

### Cadastrar pessoa

**POST /api/pessoas**

```json
{
  "nome": "Maria Silva",
  "telefone": "14999999999"
}
```

### Atualizar pessoa

**PUT /api/pessoas/1**

```json
{
  "id": 1,
  "nome": "Maria Oliveira",
  "telefone": "14988888888"
}
```

### Buscar pessoa

```http
GET /api/pessoas/1
```

### Excluir pessoa

```http
DELETE /api/pessoas/1
```

## Conceitos aplicados

Durante o desenvolvimento deste projeto, foram trabalhados os seguintes conceitos:

- Programação Orientada a Objetos (POO).
- Classes, objetos, propriedades e construtores.
- Encapsulamento, abstração, herança e polimorfismo.
- Interfaces e contratos.
- Injeção de dependência (Dependency Injection).
- Princípio da inversão de dependência.
- Separação de responsabilidades.
- Repository Pattern.
- Service Layer.
- Princípio DRY (Don't Repeat Yourself).
- Tratamento de exceções com try/catch.
- Consultas SQL parametrizadas.
- Métodos HTTP e arquitetura REST.
- Serialização e desserialização JSON.
- Gerenciamento de dependências com NuGet.
- Documentação de APIs com Swagger.
- Controle de versão com Git e GitHub.

## Objetivo de aprendizado

O principal objetivo deste projeto é compreender o ciclo completo de uma requisição em uma aplicação backend, desde o recebimento dos dados pelo Controller, passando pelas regras de negócio no Service e pelas operações do Repository, até a persistência das informações no banco de dados e o retorno da resposta HTTP.

O projeto prioriza uma implementação simples, organizada e funcional, consolidando os fundamentos necessários para o desenvolvimento de aplicações backend em C# e .NET.

## Autora

**Luana Beatriz Ribeiro Abrantes**

Estudante de Tecnologia em Sistemas Inteligentes e desenvolvedora em formação, com foco em desenvolvimento backend, C#, .NET e bancos de dados.

GitHub: [Luanaabrantes](https://github.com/Luanaabrantes)
