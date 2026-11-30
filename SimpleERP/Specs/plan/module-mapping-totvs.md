# Correspondência entre o escopo SimpleERP e a referência TOTVS

**Estado:** matriz de alinhamento; não significa que todos os módulos estão aprovados para o MVP.  
**Revisado em:** 2026-11-22.  
**Referência:** [TOTVS — O que é ERP?](https://www.totvs.com/blog/erp/o-que-e-erp/).

## Como interpretar

O escopo do SimpleERP adota a integração e a modularidade como princípios, mas não copia a organização de produto da TOTVS. Os nomes da ilustração e as áreas discutidas no texto do artigo têm granularidades diferentes; em um produto próprio, algumas áreas podem ser módulos, subáreas ou capacidades transversais.

A tabela abaixo registra a correspondência atual e torna explícitos os pontos ainda sem decisão. “MVP” indica prioridade no núcleo funcional descrito no escopo, não implementação validada.

## Mapeamento da imagem de módulos

| Área apresentada na imagem | Correspondência no SimpleERP | Fase atual do escopo | Situação / lacuna |
|---|---|---|---|
| Estoque e custos | Estoque e movimentações | Estoque básico no MVP | Controle de custos não está definido como módulo nem como requisito do MVP. |
| Faturamento | Vendas e faturamento/documentos | Vendas no MVP; faturamento fiscal posterior | Pedido de venda e contas a receber não equivalem à emissão de documento fiscal. Definir faturamento após mercado e legislação. |
| Compras | Compras | MVP funcional | Inclui pedidos/solicitações e acompanhamento; cotações, recebimento e aprovações precisam de critérios detalhados. |
| Patrimonial | Gestão de ativos e patrimônio | Não priorizado | Não aparece explicitamente no escopo atual; decidir se entra como evolução. |
| Suprimentos | Compras e cadeia de suprimentos | Compras no MVP; cadeia logística posterior | O processo básico de compras está coberto; suprimentos/logística avançados não estão detalhados. |
| Integração / análise (rótulo da ilustração) | Integração entre módulos, painéis e relatórios | Integração do fluxo no MVP; análise avançada posterior | Integração é princípio transversal, não módulo definido. APIs públicas e BI avançado ficam para depois. |
| Vendas | Vendas | MVP funcional | Pedidos, itens, estados e histórico estão previstos; fluxo detalhado depende da decisão do MVP. |
| Controladoria | Financeiro, contabilidade, custos e relatórios gerenciais | Parcial no MVP; capacidades avançadas posteriores | O nome e os limites de Controladoria não estão definidos. Atribuições estão distribuídas entre áreas previstas. |
| Materiais | Cadastros, compras e estoque | MVP funcional | Tratado de forma distribuída; ainda não existe definição de módulo independente de Materiais. |
| Business Intelligence | Painéis e relatórios | Indicadores básicos no MVP; BI avançado posterior | O escopo contempla relatórios básicos, não uma plataforma de BI avançada. |
| Financeiro | Contas a pagar/receber e fluxo de caixa básico | MVP funcional | Financeiro avançado, conciliação e orçamento ficam para evolução. |
| Contabilidade | Contabilidade | Evolução posterior | Depende do mercado, legislação e requisitos contábeis definidos. |
| Fiscal | Faturamento fiscal e obrigações tributárias | Evolução posterior | Depende de país, regime tributário, documentos e parceiros homologados. |

## Outras áreas citadas no texto do artigo

O artigo também aborda produção, gerenciamento de projetos e RH entre os módulos que podem compor um ERP. No escopo SimpleERP, eles aparecem como evoluções posteriores: produção/MRP, projetos e serviços, e pessoas/RH. CRM também está previsto como evolução posterior.

## Conclusão do alinhamento

O escopo está **conceitualmente alinhado**, mas **não está definido 1:1 conforme a imagem**. O núcleo do MVP cobre cadastros, vendas, compras, estoque básico, financeiro básico, relatórios simples e integração do fluxo escolhido. Patrimonial, custos, Controladoria, Contabilidade e Fiscal precisam de decisão própria; BI avançado, RH, produção, projetos e CRM estão classificados como evoluções.

Esta matriz serve para rastrear a referência, não para obrigar o SimpleERP a implementar todos esses módulos nem para indicar que a TOTVS usa uma arquitetura universal. O conjunto final deve ser validado com o público e o processo prioritário do produto.

## Decisões decorrentes para o produto

- [ ] Confirmar se custos será função do estoque/financeiro ou módulo separado.
- [ ] Decidir se gestão patrimonial pertence ao roadmap e em qual etapa.
- [ ] Definir limites entre Compras, Suprimentos e Materiais para navegação e responsabilidades.
- [ ] Decidir se Controladoria é nome de módulo ou conjunto de relatórios/controles transversais.
- [ ] Definir se faturamento fiscal faz parte de um MVP futuro e confirmar a jurisdição antes de especificar regras legais.
- [ ] Definir quais análises fazem parte do painel básico e quais dependem de BI avançado.
