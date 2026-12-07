# Roadmap de desenvolvimento

**Estado observado:** 2026-12-06. Esta página descreve o estado do repositório e os próximos passos propostos; benefícios de desempenho e custo ainda precisam de benchmark representativo.

## Estado atual do projeto

### Implementado no código

- Aplicação ASP.NET Core MVC em .NET 10.
- Entity Framework Core 10 configurado com o provider PostgreSQL/Npgsql 10.
- Migração inicial PostgreSQL versionada.
- Shell visual compartilhado com sidebar, topbar e footer; botão de tema claro/escuro.
- CRUD de produtos e usuários.
- O valor do produto é `decimal` no modelo e `numeric` na migração; os formulários de criação/edição usam passo decimal de 0,01.

### Parcial ou ainda sem a fundação do escopo

- Clientes e fornecedores têm modelos, `DbSet`, controllers e telas CRUD; validação operacional e isolamento multiempresa ainda precisam ser definidos.
- O modelo e as telas de usuários são cadastro básico; autenticação, vínculo a empresa e autorização por papel ainda não estão implementados.
- Existe o modelo `Empresa` e a abstração `EmpresaAtual`, que lê a claim `empresa_id`; a aplicação ainda não configura autenticação para emitir essa claim nem aplica isolamento de consultas por empresa.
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
| 8. Orquestração de desenvolvimento com Aspire | AppHost para iniciar a aplicação e PostgreSQL, mais dashboard de desenvolvimento; publicação Azure fica opcional | Planejado |
| 9. Avaliação de servidores ARM64 | Build/publicação `linux-arm64` e comparação controlada com x64 em uma região de nuvem | Avaliação técnica concluída; decisão de adoção depende de benchmark e preços reais |

A relação entre as áreas de referência da TOTVS, o MVP e as evoluções do SimpleERP está detalhada na [matriz de módulos](../Specs/plan/module-mapping-totvs.md).

## Planejamento de infraestrutura

### Aspire

Adicionar Aspire primeiro como ferramenta de desenvolvimento: centralizar a inicialização do SimpleERP e PostgreSQL, configuração de referências/dependências e observabilidade no dashboard local. Não implica migrar produção para Azure nem substituir Docker Compose sem uma decisão posterior. Antes da integração, confirmar a experiência de execução existente e manter segredos fora do AppHost e do Git.

### ARM64 em nuvem

A avaliação do projeto para `linux-arm64` não encontrou bloqueios estáticos: não há pressupostos x86, dependências NuGet nativas incompatíveis, código sensível à arquitetura ou infraestrutura single-arch detectada. Isso indica boa prontidão para um piloto, mas não comprova desempenho, compatibilidade em runtime ou economia.

ARM64 pode oferecer mais trabalho por watt e melhor relação preço/desempenho em instâncias de nuvem compatíveis. Código .NET executado nativamente pode se beneficiar do JIT e das instruções da arquitetura; serviços limitados por CPU podem ganhar throughput, reduzir latência sob carga ou atender a mesma carga com menos vCPUs. Menor consumo por unidade de trabalho também pode reduzir energia e custo operacional do provedor, mas esse efeito não garante uma conta menor para o cliente.

Antes de adotar, comparar `linux-arm64` com x64 usando a mesma região, limites de CPU/memória, versão de runtime, configuração do PostgreSQL, dados e perfil de carga. Medir throughput, latência p50/p95/p99, CPU, memória, erros e custo por mil requisições ou por operação concluída. Incluir build e publicação de imagem multi-arquitetura, inicialização a frio, conexões ao banco e execução sustentada. Confirmar preços e disponibilidade das instâncias no provedor/região escolhidos; manter x64 como alternativa até validar dependências, observabilidade e rollback.

## Próxima sequência recomendada

1. Registrar as decisões pendentes em [plano do MVP](../Specs/plan/mvp.md).
2. Aprovar modelo de empresa/conta e isolamento antes de espalhar dados de negócio em novas entidades.
3. Definir autenticação e autorização; manter cadastro simples de usuário separado do mecanismo seguro de login.
4. Fechar os requisitos dos cadastros compartilhados e só então expandir suas telas.
5. Implementar o fluxo vertical aprovado, incluindo regras, estados, integração, permissões e rastreabilidade.
6. Validar com cenários de aceite e usuários-piloto antes de planejar o deploy externo.
7. Integrar Aspire para o ciclo local de desenvolvimento, mantendo publicação em nuvem como decisão separada.
8. Executar um benchmark ARM64 contra x64 em uma infraestrutura de nuvem representativa antes de escolher arquitetura de produção.

## Atualização de status

Ao concluir uma fase, atualizar a tabela com evidência concreta (arquivos, decisão aprovada ou procedimento demonstrado). Não marcar como concluída apenas por existirem classes ou telas sem validar o comportamento e os critérios de aceite.
