# 📚 SistemaBiblioteca V5

> Aplicação web desenvolvida em **ASP.NET Core MVC (.NET 8)** e **SQL Server** para controle completo de acervo, cadastro de leitores, gestão de usuários e fluxo de empréstimos e devoluções.

![.NET](https://shields.io)
![C#](https://shields.io)
![SQL Server](https://shields.io)
![JavaScript](https://shields.io)

---

## 📖 Sobre o Projeto

Este sistema foi construído com foco em boas práticas de arquitetura de software para modernizar a administração de bibliotecas. A aplicação oferece uma interface web responsiva e um painel administrativo (Dashboard) com métricas em tempo real sobre livros, leitores e status de empréstimos.

### 💡 Inspiração e Evolução Técnica
Este projeto teve como base inicial a lógica de negócios apresentada em um Sistema Web de Biblioteca *"Sistema Web de Biblioteca en ASP.NET MVC + C#"* (Canal *Código Estudiante*). No entanto, **a aplicação foi totalmente reestruturada e modernizada** com as seguintes melhorias:
- **Migração de Framework:** Atualização completa do legado (.NET Framework) para **.NET 8.0 (ASP.NET Core MVC)**.
- **Arquitetura em Camadas:** Separação clara de responsabilidades entre Apresentação (`BibliotecaWeb`), Acesso a Dados (`BibliotecaData`) e Domínio (`BibliotecaEntidades`).
- **Padrão Repository & Injeção de Dependência:** Criação de interfaces (`ICategoriaRepositorio`, `ILivroRepositorio`, etc.) e implementações desacopladas para facilitar manutenção e testes.
- **Autenticação Baseada em Cookies:** Implementação de segurança com `Microsoft.AspNetCore.Authentication.Cookies` para controle de sessão.
- **Scripts de Banco Versionados:** Organização dos scripts T-SQL (`CriarTabelas.sql` e `CriarProcedimentos.sql`) diretamente na camada de dados.

---

## ✨ Funcionalidades

- **📊 Dashboard Gerencial:** Resumo visual com indicadores de total de livros, leitores cadastrados, empréstimos ativos e pendências.
- **📚 Gestão de Livros e Categorias:** CRUD completo de títulos (com controle de estoque, código, autor e data de publicação) e categorias literárias.
- **👥 Gestão de Leitores e Usuários:** Cadastro de leitores com geração/controle de código identificador e gerenciamento de operadores do sistema.
- **🔄 Controle de Empréstimos e Devoluções:**
  - Registro de retirada vinculando leitor e livro disponível.
  - Consulta com filtros por status do empréstimo e leitor.
  - Baixa de devolução e acompanhamento de histórico.
- **🔐 Controle de Acesso:** Tela de login segura com autenticação por cookies.

---

## 🏗️ Arquitetura e Estrutura da Solução

A solução `SistemaBiblioteca` está dividida em **3 projetos principais**:

```text
SistemaBiblioteca/
├── 📁 BibliotecaEntidades/       # Camada de Domínio (Entidades e DTOs)
│   ├── 📁 DTOs/
│   ├── Categoria.cs
│   ├── Emprestimo.cs
│   ├── Leitor.cs
│   ├── Livro.cs
│   └── Usuario.cs
│
├── 📁 BibliotecaData/            # Camada de Acesso a Dados (Repository Pattern)
│   ├── 📁 Configuracao/          # Gerenciamento da ConnectionString
│   ├── 📁 Operacoes/             # Interfaces (ILivroRepositorio, IEmprestimoRepositorio, etc.)
│   ├── 📁 Implementacao/         # Implementações ADO.NET / Stored Procedures
│   └── 📁 Scripts/               # Scripts SQL para criação do banco
│       ├── CriarTabelas.sql
│       └── CriarProcedimentos.sql
│
└── 📁 BibliotecaWeb/             # Camada de Apresentação (ASP.NET Core MVC .NET 8)
    ├── 📁 Controllers/           # Controladores MVC
    ├── 📁 Models/                # ViewModels
    ├── 📁 ViewComponents/        # Componentes reutilizáveis de UI
    ├── 📁 Views/                 # Páginas Razor (Acesso, Categoria, Dashboard, Emprestimo, Leitor, Livro, Usuario)
    ├── 📁 wwwroot/               # Arquivos estáticos (CSS, JS, bibliotecas front-end)
    ├── appsettings.json          # Configurações e String de Conexão
    └── Program.cs                # Configuração de serviços, DI e pipeline HTTP
```

---

## 🛠️ Tecnologias Utilizadas

- **Back-end:** C#, .NET 8.0, ASP.NET Core MVC
- **Banco de Dados:** Microsoft SQL Server (T-SQL & Stored Procedures)
- **Front-end:** HTML5, CSS3, JavaScript, Razor Views
- **Segurança:** ASP.NET Core Cookie Authentication

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
- [.NET 8.0 SDK](https://microsoft.com)
- [SQL Server](https://microsoft.com) (Express ou Developer) e SSMS
- Visual Studio 2022 (ou superior) / VS Code

### Passo 1: Configurar o Banco de Dados
1. Abra o **SQL Server Management Studio (SSMS)** e conecte-se à sua instância local.
2. Navegue até a pasta `BibliotecaData/Scripts/` neste repositório.
3. Execute primeiro o script **`CriarTabelas.sql`** para gerar o banco de dados `DBBiblioteca` e suas tabelas.
4. Em seguida, execute o script **`CriarProcedimentos.sql`** para criar todas as *Stored Procedures* utilizadas pelos repositórios.

### Passo 2: Configurar a String de Conexão
1. Abra o arquivo `BibliotecaWeb/appsettings.json`.
2. Ajuste o parâmetro `Data Source` em `StringConexaoSQL` para apontar para o nome do seu servidor SQL Server local:

```json
"ConnectionStrings": {
  "StringConexaoSQL": "Data Source=SEU_SERVIDOR\\SQLEXPRESS;Initial Catalog=DBBiblioteca;Integrated Security=True;TrustServerCertificate=True;"
}
```
*(Nota: Caso utilize SQL Server em versões recentes, manter `TrustServerCertificate=True;` evita erros de certificado SSL local).*

### Passo 3: Executar a Aplicação
1. Abra a solução **`SistemaBiblioteca.sln`** no Visual Studio.
2. Defina **`BibliotecaWeb`** como projeto de inicialização (*Set as Startup Project*).
3. Pressione **`F5`** (ou execute `dotnet run --project BibliotecaWeb` pelo terminal).

---

## 📄 Licença

Este projeto foi desenvolvido para fins de estudo e portfólio. Sinta-se à vontade para explorar o código e contribuir!

---

Desenvolvido por **João Pedro e Rafael Salomão** 🚀 |
