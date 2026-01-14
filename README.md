# TodoApi - API REST para Gerenciamento de Tarefas

Uma API REST robusta para gerenciamento de tarefas (To-Do) de usuários, desenvolvida com .NET 8, ASP.NET Core e Entity Framework Core.

## 📋 Funcionalidades

- ✅ Criar tarefas com título, descrição, prioridade e data de vencimento
- ✅ Listar tarefas com filtros por status e prioridade
- ✅ Ordenar tarefas por data de criação, vencimento ou prioridade
- ✅ Paginação com limite máximo de 50 itens por página
- ✅ Atualizar tarefas (não permite atualizar concluídas)
- ✅ Marcar tarefas como concluídas
- ✅ Remover tarefas
- ✅ Isolamento de dados por usuário (via header X-User-Id)
- ✅ Validações robustas com mensagens claras
- ✅ Tratamento centralizado de exceções com ProblemDetails
- ✅ Documentação interativa com Swagger

## 🛠️ Tecnologias

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQLite
- xUnit, Moq
- Swagger/Swashbuckle

## 📦 Pré-requisitos

- .NET 8 SDK instalado
- Visual Studio Code ou Visual Studio (opcional)

## 🚀 Como Rodar

### 1. Clonar o repositório

```bash
git clone <url-do-repositorio>
cd teste/TodoApi
```

### 2. Restaurar dependências

```bash
dotnet restore
```

### 3. Aplicar migrations (criar banco de dados)

```bash
dotnet ef database update
```

### 4. Executar a aplicação

```bash
dotnet run
```

A API estará disponível em: **http://localhost:5095**

A documentação Swagger estará em: **http://localhost:5095/swagger**

## 🧪 Como Executar os Testes

### Executar todos os testes

```bash
dotnet test
```

### Executar testes com cobertura verbosa

```bash
dotnet test --verbosity detailed
```

### Executar testes de um projeto específico

```bash
dotnet test TodoApi.Tests/TodoApi.Tests.csproj
```

## 📚 Estrutura do Projeto

```
TodoApi/
├── src/
│   ├── main/
│   │   ├── Api/
│   │   │   ├── Controllers/          # Endpoints da API
│   │   │   └── Middleware/           # Middlewares (tratamento de erros)
│   │   ├── Application/
│   │   │   ├── Common/               # Utilidades comuns
│   │   │   ├── DTOs/                 # Transfer Objects
│   │   │   ├── Interfaces/           # Contratos
│   │   │   ├── Queries/              # Modelos de query
│   │   │   └── Services/             # Lógica de negócio
│   │   ├── Domain/
│   │   │   ├── Entities/             # Modelos de domínio
│   │   │   ├── Enums/                # Enumerações
│   │   │   ├── Exceptions/           # Exceções de domínio
│   │   │   └── Interfaces/           # Contratos de domínio
│   │   └── Infrastructure/
│   │       ├── Data/                 # DbContext
│   │       └── Repositories/         # Acesso a dados
│   └── test/
│       ├── Controllers/              # Testes de controllers
│       └── Services/                 # Testes de serviços
├── Properties/
│   └── launchSettings.json          # Configurações de launch
├── Migrations/                       # Migrations do Entity Framework
├── appsettings.json                 # Configurações gerais
├── appsettings.Development.json     # Configurações de desenvolvimento
├── docker-compose.yml               # Orquestração de containers
├── Dockerfile                       # Imagem Docker
├── Program.cs                       # Configuração da aplicação
├── README.md                        # Este arquivo
├── TodoApi.http                     # Requisições HTTP para teste
├── TodoApi.csproj                   # Arquivo de projeto
└── teste.sln                        # Solução Visual Studio
```

## 📝 Decisões de Design

### 1. **Atualização de Tarefas Concluídas**
- **Decisão:** Não é permitido atualizar tarefas concluídas.
- **Justificativa:** Manter integridade dos dados históricos. Tarefas concluídas são imutáveis.
- **Status Code:** 400 Bad Request com mensagem clara.

### 2. **Completar Tarefas Já Concluídas**
- **Decisão:** Lançar exceção (não idempotente).
- **Justificativa:** Operação inválida - tarefa já foi concluída.
- **Status Code:** 400 Bad Request.
- **Alternativa:** Poderia ser implementado como idempotente (retornar 200).

### 3. **Isolamento de Dados**
- **Decisão:** Usar header `X-User-Id` para isolar dados por usuário.
- **Justificativa:** Simples, sem necessidade de autenticação complexa no escopo deste desafio.
- **Segurança:** Em produção, deveria ser substituído por JWT ou OAuth2.

### 4. **Validações**
- **Título:** 3-80 caracteres (obrigatório)
- **Descrição:** Até 400 caracteres (opcional)
- **Prioridade:** 1 (baixa), 2 (média), 3 (alta)
- **PageSize:** Máximo 50 itens

## 🔗 API Endpoints

### Criar Tarefa
```http
POST /tasks
X-User-Id: user-id
Content-Type: application/json

{
  "title": "Estudar C#",
  "description": "Fazer exercícios de LINQ",
  "priority": 2,
  "dueDate": "2025-12-10T00:00:00Z"
}
```
**Resposta:** 201 Created com a tarefa criada

---

### Listar Tarefas
```http
GET /tasks?status=all&priority=2&orderBy=createdAt&direction=desc&page=1&pageSize=10
X-User-Id: user-id
```

**Parâmetros:**
- `status`: `all`, `pending`, `completed` (padrão: `all`)
- `priority`: 1, 2, 3 (opcional)
- `orderBy`: `createdAt`, `dueDate`, `priority` (padrão: `createdAt`)
- `direction`: `asc`, `desc` (padrão: `desc`)
- `page`: número da página (padrão: 1)
- `pageSize`: itens por página, máx. 50 (padrão: 10)

**Resposta:** 200 OK com lista paginada

```json
{
  "items": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "title": "Estudar C#",
      "description": "Fazer exercícios de LINQ",
      "priority": 2,
      "dueDate": "2025-12-10T00:00:00Z",
      "isCompleted": false,
      "createdAt": "2025-01-14T10:30:00Z",
      "completedAt": null
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalItems": 5,
  "totalPages": 1
}
```

---

### Buscar Tarefa por ID
```http
GET /tasks/{id}
X-User-Id: user-id
```

**Resposta:** 200 OK ou 404 Not Found

---

### Atualizar Tarefa
```http
PUT /tasks/{id}
X-User-Id: user-id
Content-Type: application/json

{
  "title": "Estudar C# - Atualizado",
  "description": "Adicionar testes unitários",
  "priority": 3,
  "dueDate": "2025-12-15T00:00:00Z"
}
```

**Resposta:** 200 OK ou 400 Bad Request (se concluída) ou 404 Not Found

---

### Concluir Tarefa
```http
PATCH /tasks/{id}/complete
X-User-Id: user-id
```

**Resposta:** 200 OK ou 400 Bad Request (se já concluída) ou 404 Not Found

---

### Remover Tarefa
```http
DELETE /tasks/{id}
X-User-Id: user-id
```

**Resposta:** 204 No Content ou 404 Not Found

## 🧪 Testes Inclusos

Os testes estão organizados em `/src/test/`:

### Testes de Serviços (TaskServiceTests.cs)
- ✅ Criar tarefa com dados válidos
- ✅ Criar tarefa com título inválido (exceção)
- ✅ Criar tarefa com prioridade inválida (exceção)
- ✅ Completar tarefa já concluída (exceção)
- ✅ Buscar tarefa inexistente (exceção)
- ✅ Listar tarefas com pageSize > 50 (exceção)
- ✅ Atualizar tarefa concluída (exceção)
- ✅ Remover tarefa (sucesso)

### Testes de Controllers (TaskControllerTests.cs)
- ✅ Criar tarefa retorna 201
- ✅ Criar tarefa sem userId retorna 400
- ✅ Listar tarefas retorna 200
- ✅ Listar tarefas sem userId retorna 400
- ✅ Buscar por ID retorna 200
- ✅ Atualizar tarefa retorna 200
- ✅ Completar tarefa retorna 200
- ✅ Remover tarefa retorna 204

## 📞 Testando a API

### Usando o arquivo TodoApi.http
O arquivo `TodoApi.http` na raiz do projeto contém exemplos de requisições para testar todos os endpoints usando a extensão "REST Client" do VS Code.

**Exemplo de uso:**
1. Abrir `TodoApi.http`
2. Clicar em "Send Request" acima de cada requisição

### Usando cURL

```bash
# Criar tarefa
curl -X POST http://localhost:5095/tasks \
  -H "Content-Type: application/json" \
  -H "X-User-Id: user-123" \
  -d '{
    "title": "Study C#",
    "description": "Learn LINQ",
    "priority": 2,
    "dueDate": "2025-12-10T00:00:00Z"
  }'

# Listar tarefas
curl -X GET "http://localhost:5095/tasks?status=all&page=1&pageSize=10" \
  -H "X-User-Id: user-123"

# Completar tarefa
curl -X PATCH http://localhost:5095/tasks/{id}/complete \
  -H "X-User-Id: user-123"
```

### Usando Postman
Importe o arquivo `TodoApi.http` ou configure manualmente os endpoints.

## 🔍 Validações e Status Codes

| Cenário | Status | Mensagem |
|---------|--------|----------|
| Requisição válida | 201/200/204 | Sucesso |
| Título < 3 caracteres | 400 | "Título inválido." |
| Título > 80 caracteres | 400 | "Título inválido." |
| Prioridade < 1 ou > 3 | 400 | "Prioridade inválida." |
| Atualizar tarefa concluída | 400 | "Não é permitido atualizar tarefa concluída." |
| Completar tarefa já concluída | 400 | "Tarefa já concluída." |
| PageSize > 50 | 400 | "PageSize máximo é 50." |
| Recurso não encontrado | 404 | "Tarefa não encontrada." |
| Header X-User-Id ausente | 400 | "Header X-User-Id é obrigatório." |
| Erro inesperado | 500 | "An unexpected error occurred..." |

## 📊 Cobertura de Testes

Os testes estão localizados em `src/test/` com a seguinte estrutura:
- **Controllers/**: Testes de controllers e endpoints
- **Services/**: Testes de serviços e lógica de negócio

Para executar todos os testes:
```bash
dotnet test
```

## 🐳 Docker e Docker Compose

### Usando Docker Compose (Recomendado)

```bash
# Construir e executar com Docker Compose
docker-compose up --build

# Executar em background
docker-compose up -d --build

# Parar containers
docker-compose down
```

A API estará disponível em: **http://localhost:5095**

### Usando Docker direto

```bash
# Build da imagem
docker build -t todoapi .

# Executar container
docker run -p 5095:5095 todoapi

# Executar com volume para persistência
docker run -p 5095:5095 -v $(pwd)/todo.db:/app/todo.db todoapi
```

### Verificar se está rodando

```bash
# Ver logs
docker-compose logs -f todoapi

# Testar endpoint
curl http://localhost:5095/swagger
```

## 📖 Diferenciais Implementados

✅ **EF Core + SQLite + Migrations** - Persistência com banco de dados relacional
✅ **Middleware de Exception Handling** - Tratamento padronizado com ProblemDetails
✅ **Princípios SOLID** - Design limpo e mantenível
✅ **Testes Unitários e Integração** - Cobertura completa (54+ testes)
✅ **Swagger** - Documentação interativa
✅ **Docker & Docker Compose** - Containerização para fácil deploy
✅ **Logging** - ILogger estruturado
✅ **Validações Robustas** - Mensagens claras e consistentes

## 🚀 Próximos Passos / Melhorias Futuras

- [ ] Adicionar autenticação JWT
- [ ] Implementar Serilog para logs estruturados em arquivo
- [ ] Adicionar rate limiting
- [ ] Implementar soft delete (IsDeleted flag)
- [ ] Adicionar tags/categorias de tarefas
- [ ] Implementar notificações de tarefas vencidas
- [ ] Testes de performance/carga
- [ ] Deploy em Azure/AWS com CI/CD (GitHub Actions)
- [ ] Adicionar versionamento de API (API v2)
- [ ] Implementar cache com Redis

## 📄 Licença

Este projeto é fornecido como é, para fins educacionais.

## 👤 Autor

Desenvolvido como desafio técnico de avaliação de fundamentos em C#/.NET.

---

**Última atualização:** 14 de Janeiro de 2026
