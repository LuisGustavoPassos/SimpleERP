# Roadmap de desenvolvimento

**Estado observado:** 2026-11-22. Esta página descreve o que foi encontrado no repositório nesta revisão; não é uma declaração de que os fluxos foram testados ou aceitos.

## Estado atual do projeto

### Implementado no código

- Aplicação ASP.NET Core MVC em .NET 8.
- Entity Framework Core configurado com o provider PostgreSQL/Npgsql.
- Migração inicial PostgreSQL versionada.
- Shell visual compartilhado com sidebar, topbar e footer; botão de tema claro/escuro.
- CRUD de produtos e usuários.
- O valor do produto é `decimal` no modelo e `numeric` na migração; os formulários de criação/edição usam passo decimal de 0,01.

### Parcial ou ainda sem a fundação do escopo

- Existem modelos de cliente e fornecedor, mas não há CRUD correspondente nem `DbSet` para eles no `Context` observado.
- O modelo e as telas de usuários são cadastro básico; autenticação, vínculo a empresa e autorização por papel ainda não estão implementados.
- Não há entidade de empresa, empresa ativa ou isolamento multiempresa observado.
- A pasta do projeto não contém configuração Compose versionada para reproduzir o banco local.

### Não iniciado, conforme o escopo

- Cadastro e configuração de empresa/unidade.
- Permissões por módulo/ação e trilha de auditoria.
- Pedidos de venda/compra, movimentações de estoque e contas a pagar/receber integrados.
- Painéis e relatórios operacionais.
- Deploy de produção, monitoramento, backup externo e procedimento de restauração.

## Fases propostas

| Fase | Resultado | Situação |
|---|---|---|
| 0. Decisões do MVP | Público, modelo multiempresa, módulos, fluxo e critérios de aceite definidos | Pendente |
| 1. Arquitetura | Isolamento de dados, identidade, permissões, auditoria, configuração e operação definidos | Pendente; banco e framework já escolhidos para o protótipo |
| 2. Fundação | Autenticação, empresas, vínculos e contexto da empresa ativa | Não iniciado |
| 3. Cadastros compartilhados | Clientes, fornecedores, itens, categorias, unidades e condições | Produtos e usuários têm CRUD básico; demais pendentes |
| 4. Fluxo vertical do MVP | Um processo comercial ligado a estoque e financeiro | Não iniciado |
| 5. Validação do piloto | Critérios de aceite, segurança, usabilidade e recuperação verificados | Não iniciado |
| 6. Produção inicial | Deploy, HTTPS, monitoramento, backup e restauração demonstrados | Não iniciado |
| 7. Escala | Redundância/failover se as metas de serviço exigirem | Condicional |

A relação entre as áreas de referência da TOTVS, o MVP e as evoluções do SimpleERP está detalhada na [matriz de módulos](../Specs/plan/module-mapping-totvs.md).

## Próxima sequência recomendada

1. Registrar as decisões pendentes em [plano do MVP](../Specs/plan/mvp.md).
2. Aprovar modelo de empresa/conta e isolamento antes de espalhar dados de negócio em novas entidades.
3. Definir autenticação e autorização; manter cadastro simples de usuário separado do mecanismo seguro de login.
4. Fechar os requisitos dos cadastros compartilhados e só então expandir suas telas.
5. Implementar o fluxo vertical aprovado, incluindo regras, estados, integração, permissões e rastreabilidade.
6. Validar com cenários de aceite e usuários-piloto antes de planejar o deploy externo.

## Atualização de status

Ao concluir uma fase, atualizar a tabela com evidência concreta (arquivos, decisão aprovada ou procedimento demonstrado). Não marcar como concluída apenas por existirem classes ou telas sem validar o comportamento e os critérios de aceite.
