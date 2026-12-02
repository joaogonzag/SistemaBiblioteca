# Sistema Biblioteca

Aplicação web em **ASP.NET Core MVC (.NET 8)** e **SQL Server** para gerenciar o dia a dia de uma biblioteca: cadastro de livros e categorias, registro de leitores, controle de empréstimos e um dashboard com os principais números do acervo.

Projeto desenvolvido em dupla por **João Pedro** e **Rafael Salomão** para praticar arquitetura em camadas, ADO.NET com Stored Procedures e autenticação por cookies no .NET 8.

## Sobre o projeto

A ideia inicial veio de um sistema de biblioteca em ASP.NET MVC clássico (canal *Código Estudiante*). Em vez de apenas copiar o projeto antigo, reestruturamos a solução do zero para **.NET 8**, organizando o código em três camadas e adaptando todas as telas, entidades e regras de negócio para português.

O que aplicamos na prática:
- **Separação em 3 camadas:** domínio (`BibliotecaEntidades`), acesso a dados (`BibliotecaData`) e aplicação web (`BibliotecaWeb`).
- **ADO.NET + Stored Procedures:** comunicação direta com o SQL Server usando `SqlConnection` / `SqlCommand` assíncronos e procedures com transações e parâmetros de saída.
- **Repository Pattern + DI:** repositórios desacoplados por interfaces e registrados na injeção de dependência nativa do ASP.NET Core.
- **Autenticação por Cookies:** proteção das rotas com `[Authorize]`, sessão de 20 minutos e exibição do usuário logado via `ViewComponent`.

## O que o sistema faz

- **Dashboard:** exibe em tempo real o total de livros cadastrados, leitores, empréstimos realizados (não cancelados) e devoluções concluídas.
- **Livros e Categorias:** cadastro completo com controle de quantidade em estoque e geração automática de código sequencial (`LV0001`, `LV0002`...).
- **Leitores e Usuários:** cadastro de leitores com código automático (`LT0001`...) e gerenciamento de usuários que operam o sistema.
- **Empréstimos, Devoluções e Cancelamentos:**
  - Busca dinâmica de leitor e livro com **Select2**.
  - Validação de estoque disponível e **limite de até 3 empréstimos pendentes por leitor**.
  - Baixa automática no estoque ao emprestar e reposição automática ao devolver ou cancelar.
  - Listagem e busca rápida nas tabelas com **DataTables** e alertas com **SweetAlert2**.

## Estrutura da solução

```text
SistemaBiblioteca/
├── BibliotecaEntidades/       # Entidades de domínio e DashboardDTO
├── BibliotecaData/            # ConnectionStrings, interfaces (Operacoes/), repositórios ADO.NET e scripts SQL
│   └── Scripts/
│       ├── CriarTabelas.sql
│       └── CriarProcedimentos.sql
└── BibliotecaWeb/             # ASP.NET Core MVC (.NET 8)
    ├── Controllers/           # Acesso, Categoria, Emprestimo, Erro, Home, Leitor, Livro, Usuario
    ├── Models/                # ViewModels (VMUsuarioLogin, ErrorViewModel)
    ├── ViewComponents/        # MenuUsuarioComponent
    ├── Views/                 # Páginas Razor (Acesso, Categoria, Emprestimo, Erro, Home, Leitor, Livro, Shared, Usuario)
    ├── wwwroot/               # CSS, JS por tela (wwwroot/Views/*) e libs (Bootstrap, DataTables, Select2, SweetAlert2)
    ├── appsettings.json
    └── Program.cs
```

## Tecnologias

- **Back-end:** C#, .NET 8, ASP.NET Core MVC, ADO.NET (`System.Data.SqlClient`)
- **Banco de dados:** SQL Server (T-SQL e Stored Procedures)
- **Front-end:** Razor Views, Bootstrap 5, jQuery, DataTables, Select2 e SweetAlert2

## Como rodar localmente

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)
- SQL Server (Express ou Developer) e SSMS

### 1. Criar o banco de dados
1. Conecte-se à sua instância local no **SQL Server Management Studio (SSMS)**.
2. Execute o script `BibliotecaData/Scripts/CriarTabelas.sql` para criar o banco `DBBiblioteca`, as tabelas e os dados iniciais.
3. Em seguida, execute `BibliotecaData/Scripts/CriarProcedimentos.sql` para criar todas as Stored Procedures.

### 2. Ajustar a string de conexão
No arquivo `BibliotecaWeb/appsettings.json`, altere o `Data Source` em `StringConexaoSQL` para o nome da sua instância do SQL Server:

```json
"ConnectionStrings": {
  "StringConexaoSQL": "Data Source=SEU_SERVIDOR\\SQLEXPRESS;Initial Catalog=DBBiblioteca;Integrated Security=True;TrustServerCertificate=True;"
}
```

### 3. Executar
Pelo Visual Studio, defina `BibliotecaWeb` como projeto de inicialização e pressione `F5`, ou rode pelo terminal na raiz da solução:

```bash
dotnet run --project BibliotecaWeb
```

**Acesso padrão criado pelo script inicial:**
- **Usuário:** `Admin`
- **Senha:** `123`

## Melhorias futuras

- Aplicar hash de senhas no cadastro e login de usuários.
- Adicionar data prevista de devolução e alerta para empréstimos em atraso.
- Migrar de `System.Data.SqlClient` para `Microsoft.Data.SqlClient` e adicionar testes unitários nos Controllers.

---

Este projeto foi desenvolvido para fins de estudo (TCC) e portfólio.

Desenvolvido por João Pedro e Rafael Salomão!
