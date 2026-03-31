# TaskManagement

API REST para gerenciamento de tarefas construida com ASP.NET Core (.NET 10). Permite criar, listar, atualizar e remover tarefas com validacao de campos.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Swagger (Swashbuckle)

## Estrutura do Projeto

```
TaskManagement/
├── Task.API/                  # Projeto principal da API
│   ├── Controllers/           # Endpoints REST
│   ├── Properties/            # Configuracoes de execucao
│   ├── Program.cs             # Ponto de entrada da aplicacao
│   └── appsettings.json       # Configuracoes gerais
├── Task.Application/          # Logica de negocio
│   ├── Database/              # Armazenamento em memoria
│   ├── UseCases/              # Casos de uso (Create, Get, Update, Delete)
│   └── Validators/            # Validacao dos dados de entrada
├── Task.Communication/        # Contratos da API
│   ├── Requests/              # Modelos de entrada
│   └── Responses/             # Modelos de saida
└── TaskManagement.slnx        # Arquivo da solucao
```

## Pre-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado

Para verificar se ja esta instalado, execute:

```bash
dotnet --version
```

## Como Rodar

1. Clone o repositorio:

```bash
git clone https://github.com/rrafaelcosta/TaskManagement.git
cd TaskManagement
```

2. Restaure as dependencias:

```bash
dotnet restore
```

3. Execute a API:

```bash
dotnet run --project Task.API
```

A API vai iniciar em `http://localhost:5218`.

Para rodar com HTTPS:

```bash
dotnet run --project Task.API --launch-profile https
```

Nesse caso a API fica disponivel em `https://localhost:7058`.

## Como Visualizar

Com a API rodando, acesse o Swagger para explorar e testar os endpoints:

- **HTTP:** http://localhost:5218/swagger
- **HTTPS:** https://localhost:7058/swagger

## Endpoints

| Metodo | Rota              | Descricao                  |
|--------|-------------------|----------------------------|
| POST   | /api/Tasks        | Cria uma nova tarefa       |
| GET    | /api/Tasks        | Lista todas as tarefas     |
| GET    | /api/Tasks/{id}   | Busca uma tarefa pelo id   |
| PUT    | /api/Tasks/{id}   | Atualiza uma tarefa        |
| DELETE | /api/Tasks/{id}   | Remove uma tarefa          |

## Exemplo de Request

```json
{
  "name": "Estudar .NET",
  "description": "Revisar os conceitos de ASP.NET Core",
  "priority": "high",
  "dueDate": "2026-12-31T23:59:59",
  "status": "pending"
}
```

### Campos e Regras de Validacao

| Campo         | Tipo     | Regras                                                    |
|---------------|----------|-----------------------------------------------------------|
| name          | string   | Obrigatorio, maximo 100 caracteres                        |
| description   | string   | Opcional, maximo 500 caracteres                           |
| priority      | string   | Valores aceitos: `high`, `medium`, `low`                  |
| dueDate       | datetime | Deve ser uma data futura                                  |
| status        | string   | Valores aceitos: `pending`, `inProgress`, `completed`     |

## Observacoes

- Os dados sao armazenados em memoria. Ao encerrar a aplicacao, todas as tarefas serao perdidas.
- Nao e necessario configurar banco de dados para rodar o projeto.
