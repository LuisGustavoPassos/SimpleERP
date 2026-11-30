# Escopo do produto

**Estado:** visão inicial; decisões de MVP ainda pendentes.  
**Revisado em:** 2026-11-22.

## Visão

Construir um ERP modular, inicialmente direcionado a pequenas e médias empresas, com entrega SaaS e suporte a múltiplas empresas na plataforma. Cadastros e operações devem ser compartilhados entre módulos, com isolamento entre empresas, permissões e rastreabilidade.

O produto deve reduzir duplicidade de cadastros e lançamentos, oferecer visibilidade operacional e permitir habilitar capacidades conforme a necessidade de cada empresa. A referência conceitual é integração, centralização de dados e automação de processos; este projeto define produto próprio.

## Princípios

- **Multiempresa e isolamento:** cada usuário acessa somente empresas e dados autorizados.
- **Modularidade:** os módulos compartilham dados e processos, mas podem ser habilitados por empresa.
- **Cadastros confiáveis:** cada informação mestre deve ter uma fonte compartilhada, sem cópias divergentes entre módulos.
- **Configuração antes de customização:** preferir parâmetros, permissões e fluxos configuráveis a código exclusivo por cliente.
- **Rastreabilidade:** operações relevantes registram autoria, empresa, horário, estado e origem.
- **Segurança no servidor:** interface não substitui validação de autorização e isolamento no backend.

## Fundação da plataforma

- Autenticação, recuperação de acesso e gestão de usuários.
- Empresas, unidades, vínculos de usuário e seleção da empresa ativa.
- Papéis e permissões por módulo e ação.
- Auditoria de autenticação, configuração e operações críticas.
- Configuração segura por ambiente e procedimentos de operação, backup e restauração.

## Núcleo funcional do MVP

- **Cadastros compartilhados:** clientes, fornecedores, produtos e serviços, categorias, unidades e condições de pagamento.
- **Vendas:** propostas/pedidos, itens, estados, descontos autorizados e histórico.
- **Compras:** solicitações/pedidos, itens, fornecedores e acompanhamento.
- **Estoque:** depósitos, entradas, saídas, transferências e consulta de saldos/movimentações.
- **Financeiro básico:** contas a pagar/receber, vencimentos, baixas e fluxo previsto/realizado.
- **Painel e relatórios básicos:** indicadores filtráveis por período e unidade, conforme autorização.
- **Integração:** operações devem gerar efeitos relacionados de forma consistente, sem redigitação desnecessária, com origem rastreável e tratamento visível de falhas.

Um fluxo candidato é cadastro de cliente e produto → pedido de venda → movimentação de estoque → conta a receber. Ele ainda precisa ser aprovado como prioridade do MVP.

A correspondência entre os nomes da referência TOTVS e os módulos/etapas do SimpleERP está registrada em [matriz de módulos](../Specs/plan/module-mapping-totvs.md). O alinhamento é conceitual, não uma reprodução 1:1.

## Evoluções posteriores

Faturamento/fiscal, contabilidade avançada, produção/MRP, RH, CRM, projetos/serviços, logística avançada, canais de venda, BI, GED, automação BPM, aplicativo móvel, portal do contador e APIs públicas. Cada item depende de validação de mercado, requisitos legais e prioridade.

## Operação prevista

A hospedagem inicial pretendida é uma VM Oracle Cloud autogerenciada, com aplicação e banco em contêineres. Essa topologia é para validação inicial e possui ponto único de falha. Exige armazenamento persistente, segredos fora do código, HTTPS, monitoramento, backup externo à VM e teste de restauração. Não representa garantia de alta disponibilidade.

## Decisões pendentes

1. Mercado e legislação iniciais.
2. Perfil de cliente prioritário.
3. Modelo de conta, empresa e filiais.
4. Módulos e processo ponta a ponta do MVP.
5. Aprovações necessárias no MVP.
6. Limites de personalização.
7. Plano de implantação, suporte e cobrança.
8. Capacidade da VM, domínio e publicação externa ou piloto restrito.
9. Política de backup externo e metas de recuperação.

## Critérios gerais de sucesso

- Uma empresa consegue configurar usuários e permissões e iniciar a operação.
- O fluxo principal percorre cadastros, operação comercial, estoque e financeiro conforme o escopo aprovado.
- Usuários com acesso a mais de uma empresa alternam entre elas sem cruzar dados.
- Operações integradas são rastreáveis e não geram efeitos duplicados.
- Relatórios respeitam filtros, permissões e isolamento.
- Usuários-piloto conseguem concluir tarefas centrais com orientação documentada.
