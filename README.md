# API de Gestão de Funcionários

API REST para autenticação e gerenciamento de funcionários, construída com ASP.NET Core e SQL Server.

## Tecnologias

- .NET 10
- SQL Server e ADO.NET (`Microsoft.Data.SqlClient`)
- JWT Bearer para autenticação e autorização por perfil
- Swagger UI para explorar e testar a API

## Pré-requisitos

- .NET SDK 10 para executar localmente
- SQL Server acessível pela aplicação
- Docker, para executar em container

## Banco de dados

O script de criação está em `GestaoFuncionario/sql/CriarTabelaFuncionario.sql`. Execute-o no SQL Server antes de iniciar a API. Ele cria o banco `DB_GESTAOFUNCIONARIOS` se ainda não existir e cria a tabela `dbo.Funcionario`.

A aplicação usa uma connection string configurável. O valor padrão em `GestaoFuncionario/appsettings.json` é para desenvolvimento local com autenticação integrada do Windows. Para outro servidor, configure `ConnectionStrings__DefaultConnection` como variável de ambiente ou use User Secrets. O login do SQL Server e a senha devem ser configurados localmente e nunca adicionados ao repositório.

## Configuração local

A chave JWT é obrigatória e deve ter pelo menos 32 bytes. Para gerar uma chave local e guardá-la em User Secrets:

```powershell
$project = ".\GestaoFuncionario\GestaoFuncionario.csproj"
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))) --project $project
```

Para criar o primeiro administrador automaticamente, configure também o e-mail e uma senha inicial (mínimo de 12 caracteres). O provisionamento ocorre na inicialização e não substitui nem altera uma conta existente:

```powershell
dotnet user-secrets set "BootstrapAdmin:Email" "admin@exemplo.com" --project $project
dotnet user-secrets set "BootstrapAdmin:Password" "defina-uma-senha-forte-localmente" --project $project
```

Use seus próprios valores; não reutilize os exemplos acima como credenciais. User Secrets é apropriado para desenvolvimento local, não para armazenar segredos em produção.

## Executar localmente

Na raiz do repositório:

```powershell
dotnet run --project .\GestaoFuncionario\GestaoFuncionario.csproj
```

O perfil do Visual Studio abre o Swagger automaticamente. Com `dotnet run`, acesse `https://localhost:7068/swagger` ou `http://localhost:5188/swagger`. O Swagger está habilitado apenas no ambiente `Development`.

## Executar com Docker

Construa a imagem na raiz do repositório:

```powershell
docker build -t gestao-funcionario-api .
```

Configure as variáveis de ambiente no seu ambiente ou em um arquivo `.env` **local** (ignorado pelo Git):

```text
ASPNETCORE_ENVIRONMENT=Development
Jwt__Key=<chave-aleatoria-com-pelo-menos-32-bytes>
ConnectionStrings__DefaultConnection=<connection-string-do-seu-sql-server>
BootstrapAdmin__Email=<email-do-primeiro-administrador>
BootstrapAdmin__Password=<senha-forte-com-pelo-menos-12-caracteres>
```

A connection string deve apontar para um SQL Server acessível a partir do container. Para SQL Server no host Windows, use `host.docker.internal` como servidor e configure autenticação SQL; autenticação integrada do Windows do `appsettings.json` não é compartilhada pelo container. Não publique nem versione o arquivo `.env`.

Inicie o container:

```powershell
docker run --rm -p 8080:8080 --env-file .env --name gestao-funcionario-api gestao-funcionario-api
```

Com `ASPNETCORE_ENVIRONMENT=Development`, o Swagger estará em `http://localhost:8080/swagger`. Para produção, use um gerenciador de segredos, configure `ASPNETCORE_ENVIRONMENT=Production` e não exponha Swagger sem uma decisão explícita de segurança.

## Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| `POST` | `/api/Auth/LoginFuncionario` | Público | Autentica e retorna token JWT. |
| `POST` | `/api/Auth/CadastrarFuncionario` | Administrador | Cadastra funcionário com perfil `Administrador` ou `Comum`. |
| `PUT` | `/api/Auth/AlterarSenha` | Autenticado | Altera a senha do usuário autenticado. |
| `GET` | `/api/Funcionario/ObterFuncionarios` | Administrador ou Comum | Lista funcionários. |
| `GET` | `/api/Funcionario/ObterFuncionarioPorId/{id}` | Administrador ou Comum | Obtém um funcionário pelo ID. |
| `PUT` | `/api/Funcionario/AtualizarFuncionario/{id}` | Administrador | Atualiza os dados do funcionário. |
| `DELETE` | `/api/Funcionario/RemoverFuncionario/{id}` | Administrador | Remove permanentemente o funcionário. |

As rotas protegidas exigem o cabeçalho `Authorization: Bearer <token>`. As respostas da API incluem uma mensagem; senhas são armazenadas com hash e não são incluídas nos resultados.

## Organização do código

- `Controllers`: rotas HTTP e autorização
- `Service`: regras e orquestração da aplicação
- `Repository`: acesso ao SQL Server com ADO.NET e parâmetros
- `Entities`, `Request` e `Response`: modelos internos e contratos da API
- `Middleware`: tratamento padronizado de erros
- `GestaoFuncionario/sql`: scripts SQL
