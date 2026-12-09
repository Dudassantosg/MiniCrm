# Mini CRM - Sistema de Gerenciamento de Clientes

API REST em C# e ASP.NET Core para uma pequena empresa organizar seus clientes, registrar os atendimentos feitos a cada um e acompanhar quem está há muito tempo sem contato.

Projeto de portfólio para vagas de desenvolvimento backend júnior.

## Objetivo

Reproduzir, em escala pequena, o que um CRM faz no dia a dia de uma equipe de atendimento e vendas:

- manter o cadastro de clientes;
- guardar o histórico de contatos com cada cliente;
- mostrar quais clientes precisam de acompanhamento.

O foco do projeto é a parte backend: modelagem do banco, regras de negócio separadas dos controllers, validação, tratamento de erros e testes.

## Tecnologias

| Tecnologia | Uso |
| --- | --- |
| C# / .NET 10 | Linguagem e plataforma |
| ASP.NET Core Web API | Endpoints REST |
| Entity Framework Core 9 | Acesso a dados e migrations |
| Pomelo.EntityFrameworkCore.MySql 9 | Provedor do EF Core para MySQL |
| MySQL 8 | Banco de dados |
| Swagger (Swashbuckle) | Documentação e teste interativo da API |
| xUnit | Testes unitários |
| Git e GitHub | Controle de versão |

Observação sobre as versões: o .NET 10 é a versão com suporte de longo prazo atual. O Pomelo ainda não tem versão estável para o EF Core 10, então o projeto usa EF Core 9 com Pomelo 9.0.0 rodando em `net10.0`, combinação indicada pelos mantenedores do Pomelo. Quando existir uma versão estável do Pomelo para o EF Core 10, basta atualizar os pacotes.

## Funcionalidades

**Clientes**

- Cadastrar, consultar (todos ou por id), atualizar e excluir.
- Buscar por parte do nome.
- Filtrar por status (Ativo ou Inativo).

**Atendimentos**

- Registrar, consultar (todos ou por id), atualizar e excluir.
- Consultar o histórico de um cliente.
- Tipos de contato: Telefone, Email ou Presencial.

**Acompanhamento**

- Listar clientes ativos sem atendimento recente (por padrão, nos últimos 30 dias).
- Listar a quantidade de atendimentos de cada cliente.

### Regras de negócio

- O e-mail do cliente é único. Ele é salvo sem espaços nas pontas e em letras minúsculas.
- Um atendimento sempre pertence a um cliente que já existe, e não troca de cliente depois de criado.
- A data do contato não pode estar no futuro. Se não for informada, usa-se o momento atual.
- Cliente que já tem atendimentos não pode ser excluído, para não perder o histórico. Nesse caso ele deve ser marcado como inativo.
- Em "sem atendimento recente" entram apenas clientes ativos, e conta o último contato registrado (clientes sem nenhum contato também aparecem).
- Ao atualizar um cliente sem informar o status, o status atual é mantido.

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| POST | `/api/clientes` | Cadastra um cliente |
| GET | `/api/clientes?nome=&status=` | Lista clientes, com filtros opcionais |
| GET | `/api/clientes/{id}` | Consulta um cliente |
| PUT | `/api/clientes/{id}` | Atualiza um cliente |
| DELETE | `/api/clientes/{id}` | Exclui um cliente |
| GET | `/api/clientes/sem-atendimento-recente?dias=30` | Clientes ativos sem contato no período |
| GET | `/api/clientes/quantidade-de-atendimentos` | Quantidade de atendimentos por cliente |
| GET | `/api/clientes/{clienteId}/atendimentos` | Histórico de atendimentos de um cliente |
| POST | `/api/atendimentos` | Registra um atendimento |
| GET | `/api/atendimentos` | Lista todos os atendimentos |
| GET | `/api/atendimentos/{id}` | Consulta um atendimento |
| PUT | `/api/atendimentos/{id}` | Atualiza um atendimento |
| DELETE | `/api/atendimentos/{id}` | Exclui um atendimento |

Códigos de resposta usados: 200, 201, 204, 400 (dados inválidos), 404 (não encontrado), 409 (conflito, como e-mail repetido) e 422 (regra de negócio, como data no futuro). Os erros seguem o formato `ProblemDetails`.

## Estrutura das pastas

```
MiniCrm/
├── MiniCrm.sln
├── README.md
├── .gitignore
├── database/
│   ├── 01_criar_banco.sql
│   └── 02_dados_demonstracao.sql
├── src/
│   └── MiniCrm.Api/
│       ├── Controllers/      recebem as requisições HTTP e chamam os serviços
│       ├── Services/         regras de negócio
│       ├── Entities/         classes que representam as tabelas
│       ├── Dtos/             objetos de entrada e saída da API
│       ├── Data/             DbContext e mapeamento do banco
│       ├── Migrations/       migrations do Entity Framework Core
│       ├── Exceptions/       exceções das regras de negócio
│       ├── Middleware/       tratamento central de erros
│       └── Program.cs        configuração da aplicação
└── tests/
    └── MiniCrm.Tests/        testes unitários com xUnit
```

O fluxo de uma requisição é: Controller, Service, DbContext, MySQL. O controller só trata HTTP; as decisões ficam no service.

## Modelo do banco de dados

Um cliente tem vários atendimentos (relação 1 para N).

```
Clientes 1 ────< N Atendimentos
```

**Clientes**

| Coluna | Tipo | Restrições |
| --- | --- | --- |
| Id | INT | Chave primária, auto incremento |
| NomeCompleto | VARCHAR(150) | Obrigatório |
| Email | VARCHAR(150) | Obrigatório, único |
| Telefone | VARCHAR(20) | Obrigatório |
| Empresa | VARCHAR(100) | Opcional |
| Status | VARCHAR(10) | Obrigatório, apenas `Ativo` ou `Inativo` (CHECK) |
| DataCadastro | DATETIME(6) | Obrigatório, gravada em UTC |

**Atendimentos**

| Coluna | Tipo | Restrições |
| --- | --- | --- |
| Id | INT | Chave primária, auto incremento |
| ClienteId | INT | Obrigatório, chave estrangeira para `Clientes(Id)` com `ON DELETE RESTRICT` |
| Descricao | VARCHAR(500) | Obrigatório |
| DataContato | DATETIME(6) | Obrigatório, gravada em UTC |
| TipoContato | VARCHAR(20) | Obrigatório, apenas `Telefone`, `Email` ou `Presencial` (CHECK) |
| Observacoes | VARCHAR(1000) | Opcional |

Os valores de status e tipo de contato ficam gravados como texto, para que o banco seja legível em consultas SQL. A coluna `ClienteId` tem índice para acelerar a consulta do histórico.

## Como instalar e executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- MySQL 8 em execução
- Git
- Ferramenta do Entity Framework Core: `dotnet tool install --global dotnet-ef --version 9.0.0`

### 1. Clonar o repositório

```bash
git clone https://github.com/Dudassantosg/MiniCrm.git
cd MiniCrm
```

### 2. Configurar o MySQL

Entre no MySQL com um usuário administrador e crie o banco e um usuário só para a aplicação:

```sql
CREATE DATABASE minicrm CHARACTER SET utf8mb4;
CREATE USER 'minicrm_app'@'localhost' IDENTIFIED BY 'escolha_uma_senha';
GRANT ALL PRIVILEGES ON minicrm.* TO 'minicrm_app'@'localhost';
```

### 3. Configurar a conexão sem colocar a senha no código

A senha não fica em nenhum arquivo do repositório. Use o User Secrets do .NET, que guarda o valor fora da pasta do projeto:

```bash
cd src/MiniCrm.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=minicrm;User=minicrm_app;Password=escolha_uma_senha;"
cd ../..
```

Em um servidor, a mesma configuração pode vir da variável de ambiente `ConnectionStrings__DefaultConnection`.

### 4. Criar as tabelas

Pelas migrations do Entity Framework Core:

```bash
dotnet ef database update --project src/MiniCrm.Api -- --environment Development
```

O trecho `-- --environment Development` faz a ferramenta ler o User Secrets.

Se preferir usar SQL puro, existe o script `database/01_criar_banco.sql`. Use as migrations ou o script, nunca os dois no mesmo banco.

### 5. Dados de demonstração (opcional)

O arquivo `database/02_dados_demonstracao.sql` insere quatro clientes e alguns atendimentos fictícios, todos identificados como exemplo:

```bash
mysql -u minicrm_app -p minicrm < database/02_dados_demonstracao.sql
```

### 6. Executar a aplicação

```bash
dotnet run --project src/MiniCrm.Api
```

Se o navegador reclamar do certificado HTTPS de desenvolvimento, execute uma vez `dotnet dev-certs https --trust`.

### 7. Acessar o Swagger

Com a aplicação rodando, abra:

```
https://localhost:7080/swagger
```

Por ali é possível testar todos os endpoints. O Swagger só fica habilitado no ambiente de desenvolvimento.

## Como executar os testes

Na pasta raiz do repositório:

```bash
dotnet test
```

Os testes ficam em `tests/MiniCrm.Tests` e não precisam do MySQL: eles usam o banco em memória do EF Core.

O que é verificado:

- cadastro de clientes, incluindo normalização e duplicidade de e-mail;
- busca por nome e filtro por status;
- atualização de clientes e conflito de e-mail com outro cliente;
- exclusão de cliente, inclusive o bloqueio quando há atendimentos;
- registro de atendimentos e vínculo com o cliente;
- cliente inexistente e data no futuro;
- histórico por cliente, em ordem do mais recente para o mais antigo;
- clientes sem atendimento recente e quantidade de atendimentos por cliente;
- validação dos campos obrigatórios e dos formatos dos DTOs.

O banco em memória não aplica chaves estrangeiras nem índices únicos. Por isso essas regras são checadas nos services, e o comportamento real do MySQL (restrições, índice único) deve ser conferido rodando a API contra o banco.

## Exemplos de requisições e respostas

Os dados abaixo são fictícios. Nas respostas de erro, campos como `type` e `traceId` foram omitidos para simplificar.

### Cadastrar cliente

`POST /api/clientes`

```json
{
  "nomeCompleto": "Ana Exemplo",
  "email": "ana.exemplo@example.com",
  "telefone": "(61) 90000-0001",
  "empresa": "Empresa Exemplo A"
}
```

Resposta `201 Created`:

```json
{
  "id": 1,
  "nomeCompleto": "Ana Exemplo",
  "email": "ana.exemplo@example.com",
  "telefone": "(61) 90000-0001",
  "empresa": "Empresa Exemplo A",
  "status": "Ativo",
  "dataCadastro": "2026-12-03T14:20:11.4127730Z"
}
```

### E-mail já cadastrado

Resposta `409 Conflict`:

```json
{
  "title": "Conflito com os dados existentes.",
  "status": 409,
  "detail": "Já existe um cliente cadastrado com este e-mail."
}
```

### Dados inválidos

`POST /api/clientes` com nome vazio e e-mail incorreto.

Resposta `400 Bad Request`:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "NomeCompleto": ["O nome completo é obrigatório."],
    "Email": ["O e-mail informado não é válido."]
  }
}
```

### Buscar clientes por nome e status

`GET /api/clientes?nome=ana&status=Ativo`

Resposta `200 OK`:

```json
[
  {
    "id": 1,
    "nomeCompleto": "Ana Exemplo",
    "email": "ana.exemplo@example.com",
    "telefone": "(61) 90000-0001",
    "empresa": "Empresa Exemplo A",
    "status": "Ativo",
    "dataCadastro": "2026-12-03T14:20:11.4127730Z"
  }
]
```

### Registrar atendimento

`POST /api/atendimentos`

```json
{
  "clienteId": 1,
  "descricao": "Apresentação inicial dos serviços.",
  "dataContato": "2026-12-02T15:00:00Z",
  "tipoContato": "Telefone",
  "observacoes": "Pediu proposta por e-mail."
}
```

Resposta `201 Created`:

```json
{
  "id": 1,
  "clienteId": 1,
  "descricao": "Apresentação inicial dos serviços.",
  "dataContato": "2026-12-02T15:00:00Z",
  "tipoContato": "Telefone",
  "observacoes": "Pediu proposta por e-mail."
}
```

### Data do contato no futuro

Resposta `422 Unprocessable Entity`:

```json
{
  "title": "Regra de negócio não atendida.",
  "status": 422,
  "detail": "A data do contato não pode estar no futuro."
}
```

### Clientes sem atendimento recente

`GET /api/clientes/sem-atendimento-recente?dias=30`

Resposta `200 OK`:

```json
[
  {
    "id": 2,
    "nomeCompleto": "Bruno Exemplo",
    "email": "bruno.exemplo@example.com",
    "telefone": "(61) 90000-0002",
    "ultimoAtendimento": "2026-10-19T12:42:10.7098740Z"
  },
  {
    "id": 3,
    "nomeCompleto": "Carla Exemplo",
    "email": "carla.exemplo@example.com",
    "telefone": "(61) 90000-0003",
    "ultimoAtendimento": null
  }
]
```

### Quantidade de atendimentos por cliente

`GET /api/clientes/quantidade-de-atendimentos`

```json
[
  { "clienteId": 1, "nomeCompleto": "Ana Exemplo", "quantidadeAtendimentos": 2 },
  { "clienteId": 2, "nomeCompleto": "Bruno Exemplo", "quantidadeAtendimentos": 1 },
  { "clienteId": 3, "nomeCompleto": "Carla Exemplo", "quantidadeAtendimentos": 0 },
  { "clienteId": 4, "nomeCompleto": "Diego Exemplo", "quantidadeAtendimentos": 1 }
]
```

### Excluir cliente com histórico

`DELETE /api/clientes/1`

Resposta `409 Conflict`:

```json
{
  "title": "Conflito com os dados existentes.",
  "status": 409,
  "detail": "O cliente possui atendimentos registrados e não pode ser excluído. Marque-o como inativo."
}
```

## Possíveis melhorias

Itens que ficaram de fora de propósito para manter o projeto simples:

- paginação nas listagens;
- autenticação e autorização;
- testes de integração com um MySQL real.


