# SimpleERP

Sistema ERP modular em desenvolvimento, construído com ASP.NET Core MVC e PostgreSQL. O projeto está sendo estruturado como um MVP: primeiro estabelece a base da aplicação e os cadastros compartilhados; depois poderá incorporar fluxos integrados de vendas, compras, estoque e financeiro conforme o escopo for definido.

## Contexto do projeto

A proposta é atender pequenas e médias empresas com módulos que compartilham os mesmos cadastros e dados operacionais. A arquitetura considera suporte a múltiplas empresas, isolamento dos dados, permissões e rastreabilidade como objetivos do produto. Esses recursos ainda estão em construção; o estado atual é um protótipo MVC e não deve ser considerado pronto para produção.

No código atual há uma estrutura visual compartilhada, CRUDs de usuários, produtos, clientes e fornecedores, modelos de empresa e migrações do Entity Framework Core. Autenticação, autorização por empresa, isolamento multiempresa e processos completos de vendas, compras, estoque e financeiro ainda não estão implementados.

## Tecnologias

- .NET 8 / ASP.NET Core MVC
- Entity Framework Core 9.0.11
- Npgsql 9.0.4 para PostgreSQL
- PostgreSQL em container Docker

## Pré-requisitos

- Git
- .NET 8 SDK (o projeto usa `net8.0`)
- Docker Engine e Docker CLI em execução
- Ferramenta `dotnet-ef` 9.x para administrar as migrações

Confira as instalações:

```bash
dotnet --list-sdks
docker --version
docker info
```

O SDK precisa incluir suporte ao alvo .NET 8. Em distribuições Linux, instale o pacote do SDK 8 disponibilizado para sua distribuição, ou use o instalador oficial do .NET. O .NET 10 SDK também pode ser usado se sua instalação oferecer suporte ao alvo `net8.0`.

## PostgreSQL com Docker

A aplicação espera um PostgreSQL acessível pelo host. Se o container `simpleerp-postgres` já foi criado, inicie-o e confirme a porta publicada:

```bash
docker start simpleerp-postgres
docker ps --filter name=simpleerp-postgres
docker port simpleerp-postgres 5432
```

O último comando mostra a porta do host encaminhada para a porta 5432 do container. Use essa porta na connection string. Se o container já estiver em execução, `docker start` pode informar isso; basta confirmar com `docker ps`.

Se ainda não houver um banco local, crie um container de desenvolvimento com volume persistente:

```bash
docker run --name simpleerp-postgres \
  -e POSTGRES_DB=simpleerp \
  -e POSTGRES_USER=simpleerp \
  -e POSTGRES_PASSWORD=devpassword \
  -p 5432:5432 \
  -v simpleerp-postgres-data:/var/lib/postgresql/data \
  -d postgres:16
```

`devpassword` é apenas um exemplo para desenvolvimento local. Para um container já existente, `POSTGRES_DB`, `POSTGRES_USER` e `POSTGRES_PASSWORD` são os valores definidos quando ele foi inicializado; configure a aplicação com os valores reais desse container.

Para abrir o cliente `psql` dentro desse exemplo de container:

```bash
docker exec -it simpleerp-postgres psql -U simpleerp -d simpleerp
```

No `psql`, use `\q` para sair. A opção do usuário é `-U` maiúsculo.

## Configurar a conexão da aplicação

A aplicação lê `ConnectionStrings:DefaultConnection`. Configure-a como segredo de usuário no ambiente de desenvolvimento. Na raiz do repositório:

```bash
dotnet user-secrets set \
  "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=simpleerp;Username=simpleerp;Password=devpassword" \
  --project SimpleERP/SimpleERP.csproj
```

Ajuste porta, banco, usuário e senha para corresponder ao container. O User Secrets é carregado no ambiente `Development` e evita salvar a senha no Git. Não use a senha de exemplo fora de uma máquina local.

## Restaurar dependências e executar

Na raiz do repositório:

```bash
dotnet restore SimpleERP.sln
dotnet run --project SimpleERP/SimpleERP.csproj
```

O terminal exibirá os endereços locais HTTP/HTTPS. Abra um deles no navegador. Para compilar sem iniciar a aplicação:

```bash
dotnet build SimpleERP.sln
```

## Aplicar as migrações ao banco

As migrações estão versionadas em `SimpleERP/Migrations`. Instale a ferramenta global `dotnet-ef` na versão 9.0.11, compatível com a versão do EF Core usada pelo projeto:

```bash
dotnet tool install --global dotnet-ef --version 9.0.11
```

Se já estiver instalada, atualize-a para essa versão:

```bash
dotnet tool update --global dotnet-ef --version 9.0.11
```

Confirme a ferramenta e liste as migrações:

```bash
dotnet ef --version
dotnet ef migrations list \
  --project SimpleERP/SimpleERP.csproj \
  --startup-project SimpleERP/SimpleERP.csproj
```

Com o container em execução e a connection string configurada, aplique as migrações:

```bash
dotnet ef database update \
  --project SimpleERP/SimpleERP.csproj \
  --startup-project SimpleERP/SimpleERP.csproj
```

Esse comando cria ou atualiza o schema do banco conforme as migrações pendentes. Ele precisa conseguir compilar/iniciar a aplicação e conectar ao PostgreSQL. Se falhar, confira primeiro se a porta do container está publicada e se os dados da connection string correspondem aos valores usados na criação do banco.

## Estrutura principal

```text
SimpleERP.sln
SimpleERP/
├── Controllers/     # Ações MVC
├── Data/            # DbContext do Entity Framework
├── Migrations/      # Migrações versionadas
├── Models/          # Entidades do domínio
├── Services/        # Serviços da aplicação
├── ViewModels/      # Modelos específicos das telas
├── Views/           # Views Razor
└── wwwroot/         # CSS, JavaScript e bibliotecas estáticas
```

## Documentação complementar

- [Escopo do produto](SimpleERP/docs/product-scope.md)
- [Roadmap de desenvolvimento](SimpleERP/docs/roadmap.md)
- [Plano do MVP](SimpleERP/Specs/plan/mvp.md)

## Segurança e produção

Este repositório está voltado ao desenvolvimento local. Antes de qualquer implantação, será necessário definir e validar autenticação, autorização, isolamento entre empresas, armazenamento de segredos, HTTPS, backups e restauração, monitoramento e configuração de produção. Não exponha o PostgreSQL publicamente nem reutilize credenciais de desenvolvimento em produção.
