# CBTSWE2 — Prova II (IFSP Campus Cubatão)

Sistema distribuído em **.NET 10** desenvolvido para a disciplina **CBTSWE2** (Prof. Wellington Tuler Moraes — Instituto Federal de São Paulo, Campus Cubatão), integrando uma **API REST** com autenticação **JWT** e banco de dados **EF Core em memória**, uma aplicação **Desktop (WinForms)** para gestão de usuários e um **Web Site (ASP.NET Core Razor Pages)** para gestão de produtos.

## Autores

- **Luiz Felipe Gonçalves da Silva**
- **Geovanna Barros de Assunção**

---

## Arquitetura da Solução

A solução (`CBTSWE2_Prova2.sln`) está organizada em 4 projetos:

| Projeto | Tipo | Framework | Responsabilidade |
| --- | --- | --- | --- |
| `CBTSWE2_Prova2.Domain` | Class Library | `net10.0` | Entidades (`Usuario`, `Produto`) e DTOs compartilhados |
| `CBTSWE2_Prova2.API` | ASP.NET Core Web API | `net10.0` | Endpoints REST, JWT Bearer, EF Core InMemory, Seed e Swagger |
| `CBTSWE2_Prova2.Web` | ASP.NET Core Razor Pages | `net10.0` | Portal autenticado de gestão completa de Produtos |
| `CBTSWE2_Prova2.Desktop` | Windows Forms | `net10.0-windows` | Aplicação Desktop autenticada para gestão completa de Usuários |

---

## Como Executar no Visual Studio 2026 (Recomendado)

1. Abra o arquivo **`CBTSWE2_Prova2.sln`** no Visual Studio Community 2026.
2. A solução já possui o arquivo `CBTSWE2_Prova2.slnLaunch.user` configurado com o perfil **`API + Web + Desktop`** para iniciar os três projetos simultaneamente.
3. Pressione **F5** (ou clique em **Iniciar**).
   - **API / Swagger:** `https://localhost:7184/swagger` (HTTP: `http://localhost:5184`)
   - **Web Site (Produtos):** `https://localhost:7284` (HTTP: `http://localhost:5284`)
   - **Desktop (Usuários):** janela WinForms de Login aberta automaticamente

> **Sem dependência de SQL Server:** o projeto utiliza **Entity Framework Core InMemory** (`CBTSWE2_Prova2_InMemory`) com carga inicial automática ao subir a API — basta abrir e rodar.

### Execução alternativa via linha de comando (.NET CLI)

Abra três terminais na pasta raiz do repositório:

```powershell
# Terminal 1 — API
dotnet run --project CBTSWE2_Prova2.API --launch-profile https

# Terminal 2 — Web Site
dotnet run --project CBTSWE2_Prova2.Web --launch-profile https

# Terminal 3 — Aplicação Desktop
dotnet run --project CBTSWE2_Prova2.Desktop
```

---

## Credenciais Iniciais (Seed Automático)

Ao iniciar a API, caso o banco em memória esteja vazio, são criados automaticamente os seguintes usuários (com senhas armazenadas em hash via `PasswordHasher<Usuario>`) e 4 produtos iniciais vinculados ao usuário `#1`:

| ID | Usuário | Senha | Status |
| --- | --- | --- | --- |
| `1` | `admin` | `admin123` | Ativo |
| `2` | `luiz` | `123456` | Ativo |
| `3` | `geovanna` | `123456` | Ativo |

---

## Endpoints da API (`https://localhost:7184`)

### Autenticação
- `POST /api/auth/login` — Valida usuário, senha (hash) e status ativo; retorna token JWT (`Bearer`). Usuários inativos recebem `403 Forbidden`.
- `GET /api/auth/me` — Retorna os dados do usuário autenticado (`[Authorize]`).

### Usuários (`[Authorize]`)
- `GET /api/usuarios?busca=...` — Lista usuários ordenados por ID (com filtro opcional).
- `GET /api/usuarios/{id}` — Consulta um usuário por ID.
- `POST /api/usuarios` — Cadastra novo usuário (valida unicidade de nome e gera hash da senha).
- `PUT /api/usuarios/{id}` — Atualiza nome, status e opcionalmente a senha. Impede inativar o próprio usuário autenticado.
- `DELETE /api/usuarios/{id}` — Exclui usuário. Impede excluir o próprio usuário autenticado ou usuários vinculados a produtos.

### Produtos (`[Authorize]`)
- `GET /api/produtos?busca=...&status=...` — Lista produtos com filtros e nomes dos usuários de cadastro e atualização.
- `GET /api/produtos/{id}` — Consulta um produto por ID.
- `POST /api/produtos` — Cadastra produto definindo automaticamente `IdUsuarioCadastro` e `IdUsuarioUpdate` com o ID do usuário logado.
- `PUT /api/produtos/{id}` — Atualiza produto preservando `IdUsuarioCadastro` original e atualizando `IdUsuarioUpdate` com o ID do usuário logado.
- `PATCH /api/produtos/{id}/status` — Ativa/inativa produto preservando `IdUsuarioCadastro` e atualizando `IdUsuarioUpdate`.
- `DELETE /api/produtos/{id}` — Exclui produto.

> **Validação contínua de token:** a cada requisição autenticada, o evento `OnTokenValidated` verifica se o usuário ainda existe e continua ativo (`Status == true`). Caso um usuário seja inativado pelo Desktop, seu token passa a ser recusado imediatamente.

---

## Estrutura de Segurança e Auditoria

- **Senhas seguras:** todas as senhas são armazenadas com hash via `Microsoft.AspNetCore.Identity.PasswordHasher<Usuario>`.
- **Chave JWT:** configurada em `CBTSWE2_Prova2.API/appsettings.json` (com 64+ caracteres) para execução imediata em qualquer máquina, podendo ser sobrescrita via User Secrets ou variáveis de ambiente (`Jwt__Key`).
- **Auditoria de Produtos:** o Web Site exibe claramente quem cadastrou (`#ID - Nome`) e quem realizou a última alteração (`#ID - Nome`) de cada produto.
