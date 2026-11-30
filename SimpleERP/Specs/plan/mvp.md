# Plano e decisões do MVP

**Estado:** proposto; requer validação do responsável pelo produto.  
**Base:** [escopo do produto](../../docs/product-scope.md), [roadmap](../../docs/roadmap.md) e [correspondência dos módulos com a TOTVS](module-mapping-totvs.md).  
**Revisado em:** 2026-11-22.

## Objetivo

Entregar um fluxo de negócio utilizável e integrado por uma empresa-piloto, com controles de acesso e rastreabilidade suficientes para validar o produto.

## Fluxo candidato

Cadastro de cliente e produto → pedido de venda → reserva/baixa de estoque conforme a regra aprovada → conta a receber → consulta do estado e dos efeitos relacionados.

Este fluxo é uma recomendação para discussão, não uma decisão aprovada. O documento de escopo também prevê compras e contas a pagar no núcleo do MVP; a inclusão e a ordem precisam ser decididas para limitar o primeiro incremento.

## Sequência de implementação proposta

1. Decidir mercado, perfil de cliente, modelo de conta/empresa e se o piloto será externo.
2. Projetar identidade, empresa ativa, autorização e isolamento antes de acrescentar entidades vinculadas a empresas.
3. Completar cadastros compartilhados usados no fluxo escolhido.
4. Implementar o documento comercial com itens, validações, estados e histórico.
5. Integrar o documento ao estoque e ao financeiro, com consistência, prevenção de duplicidade e referência à origem.
6. Criar consultas e indicadores necessários para operar o fluxo.
7. Validar acesso, cenários operacionais, restauração e usabilidade com usuários-piloto.

Cada incremento deve incluir interface, regras de negócio, persistência, autorização, rastreabilidade e critérios de aceite. Evitar considerar o incremento pronto quando apenas a view estiver concluída.

## Registro de decisões pendentes

| ID | Decisão | Estado | Efeito |
|---|---|---|---|
| MVP-DEC-001 | Mercado inicial e jurisdição | Pendente | Define idioma, dados e requisitos legais/fiscais |
| MVP-DEC-002 | Perfil de cliente prioritário | Pendente | Define processos e prioridades de uso |
| MVP-DEC-003 | Uma empresa ou múltiplas empresas por conta | Pendente | Define hierarquia, vínculo e isolamento |
| MVP-DEC-004 | Fluxo principal do MVP e módulos necessários | Pendente | Define escopo e ordem dos incrementos |
| MVP-DEC-005 | Aprovação de vendas, compras e pagamentos | Pendente | Afeta estados, permissões e auditoria |
| MVP-DEC-006 | Campos e fluxos configuráveis no MVP | Pendente | Afeta modelo de dados e interface administrativa |
| MVP-DEC-007 | Piloto restrito ou publicação externa | Pendente | Define exigências operacionais e de segurança |
| MVP-DEC-008 | Backup externo e objetivos de recuperação | Pendente | Bloqueia uso de dados reais em produção |

## Critérios de aceite do MVP (propostos)

- Um usuário autenticado só acessa empresas e ações autorizadas.
- Usuários vinculados a mais de uma empresa podem alternar o contexto sem cruzar dados.
- Usuários conseguem concluir o fluxo aprovado usando os mesmos cadastros compartilhados.
- Os efeitos de estoque e financeiro são ligados à operação de origem e não se repetem em reprocessamentos.
- Erros de validação e falhas de integração ficam visíveis e têm procedimento de correção.
- Consultas e relatórios respeitam empresa, unidade, período e permissões.
- Há evidência de backup e restauração antes de operação com dados reais.

Aprovar ou alterar estes critérios antes de tratá-los como compromisso de entrega.
