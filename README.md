# Controle de Gastos

Aplicação Full-Stack para gerenciamento de despesas pessoais, desenvolvida com **ASP.NET Core Web API (.NET 10)** no back-end e **Angular 21 (TypeScript)** no front-end.

O projeto cobre o fluxo completo de uma aplicação web em camadas: persistência relacional com Entity Framework Core e SQLite, validações em dois níveis, paginação no banco, consultas dinâmicas com LINQ e interface SPA reativa com Angular Signals e rotas independentes.

---

## Funcionalidades

* **Despesas (`/despesas`):** cadastro, edição, exclusão e listagem paginada com filtros combináveis (categoria, mês, ano e descrição) e formatação monetária/data em `pt-BR`.
* **Categorias (`/categorias`):** CRUD completo de categorias com regra de negócio que impede a exclusão de categorias vinculadas a despesas existentes.
* **Painel de Resumo (`/resumo`):** consolidação de total geral, quantidade de lançamentos e totais agrupados por categoria, com filtros opcionais por mês e ano.

---

## Tecnologias Utilizadas

### Back-end (`ControleDeGastos.Api`)
* **.NET 10 LTS** (ASP.NET Core Web API)
* **Entity Framework Core** + **SQLite** (Migrations e relacionamento 1:N)
* **LINQ** (`AsQueryable`, `Include`, `GroupBy`, `Skip`/`Take`)
* **DataAnnotations** (validação automática de entrada nos DTOs)
* **Swagger / OpenAPI** para documentação e testes interativos

### Front-end (`controle-de-gastos-web`)
* **Angular 21** (Standalone Components)
* **TypeScript**
* **Angular Signals** para gerenciamento de estado reativo
* **Angular Router** para navegação SPA (`/despesas`, `/categorias`, `/resumo`)
* **HttpClient & RxJS Observables** para comunicação com a API
* **CSS3** (Grid e Flexbox) com estilos globais e encapsulados por componente

---

## Arquitetura do Projeto

```text
ControleDeGastos/
├── ControleDeGastos.Api/          # Back-end (.NET 10)
│   ├── Controllers/               # Camada HTTP (rotas e status codes)
│   ├── Services/                  # Regras de negócio e consultas EF Core
│   ├── DTOs/                      # Contratos de entrada e saída (JSON)
│   ├── Models/                    # Entidades do banco (Categoria e Despesa)
│   ├── Data/                      # AppDbContext
│   └── Migrations/                # Versionamento do banco SQLite
│
└── controle-de-gastos-web/        # Front-end (Angular 21)
    └── src/app/
        ├── models/                # Interfaces TypeScript
        ├── services/              # Comunicação HTTP com a API
        └── pages/                 # Telas independentes (despesas, categorias, resumo)
```

---

## Principais Endpoints da API

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/Despesas` | Lista despesas com paginação (`pagina`, `tamanhoPagina`) e filtros opcionais (`categoriaId`, `mes`, `ano`, `descricao`, `valorMin`, `valorMax`) |
| `GET` | `/api/Despesas/{id}` | Busca uma despesa por ID |
| `POST` | `/api/Despesas` | Cadastra uma nova despesa |
| `PUT` | `/api/Despesas/{id}` | Atualiza uma despesa existente |
| `DELETE` | `/api/Despesas/{id}` | Remove uma despesa |
| `GET` | `/api/Despesas/resumo` | Retorna total geral, quantidade e totais agrupados por categoria (`mes`, `ano` opcionais) |
| `GET` | `/api/Despesas/resumo-anual` | Retorna totais mensais de um ano específico (`ano`) |
| `GET` | `/api/Despesas/totais-por-ano` | Retorna o consolidado de gastos agrupado por ano |
| `GET` | `/api/Categorias` | Lista todas as categorias |
| `GET` | `/api/Categorias/{id}/detalhes` | Retorna detalhes da categoria, total gasto e suas despesas |
| `POST` | `/api/Categorias` | Cadastra uma nova categoria |
| `PUT` | `/api/Categorias/{id}` | Atualiza o nome de uma categoria |
| `DELETE` | `/api/Categorias/{id}` | Exclui uma categoria (bloqueia se houver despesas vinculadas) |

---

## Como Executar o Projeto Localmente

### Pré-requisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Node.js](https://nodejs.org/) e [Angular CLI](https://angular.dev/)

### 1. Clonar o repositório
```bash
git clone https://github.com/SEU-USUARIO/ControleDeGastos.git
cd ControleDeGastos
```

### 2. Executar o Back-end (API)
```bash
cd ControleDeGastos.Api
dotnet ef database update
dotnet run
```
* A API ficará disponível em `http://localhost:5011`
* Documentação Swagger: `http://localhost:5011/swagger`

### 3. Executar o Front-end (Angular)
Em um novo terminal, a partir da pasta raiz do repositório:
```bash
cd controle-de-gastos-web
npm install
ng serve
```
* A aplicação abrirá em `http://localhost:4200` (o CORS da API já está configurado para esta origem).

---
