# Princípios do produto e da arquitetura

**Estado:** princípios derivados do escopo do produto; decisões técnicas específicas ainda precisam ser registradas separadamente.  
**Revisado em:** 2026-11-22.

## Produto

1. **Integração por processo:** módulos relacionados reutilizam identificadores, cadastros e regras; entregar telas isoladas não conclui um fluxo do ERP.
2. **Uma fonte confiável por cadastro:** cadastros compartilhados devem ser referenciados por vendas, compras, estoque e financeiro.
3. **Configuração controlada:** preferir parâmetros suportados pelo produto a bifurcações de código por cliente.
4. **Evolução por etapas:** requisitos legais e setoriais entram após mercado, jurisdição e necessidade estarem definidos.

## Dados e segurança

1. **Isolamento multiempresa é requisito do produto:** consultas, gravações, arquivos, tarefas e relatórios devem respeitar a empresa autorizada.
2. **Autorização no servidor:** esconder links ou botões na interface nunca é controle de acesso suficiente.
3. **Operações rastreáveis:** registrar usuário, empresa, horário, origem e transições relevantes para operações críticas.
4. **Efeitos integrados consistentes:** evitar lançamentos duplicados; relacionar efeitos financeiros e de estoque à operação de origem.
5. **Segredos fora do repositório:** documentação, código e imagens não devem conter credenciais reais.

## Operação e usabilidade

1. Configuração local, homologação e produção devem ser separadas.
2. Implantação deve preservar dados em armazenamento durável e ter backup restaurável.
3. Falhas de processamento e integração devem ser observáveis e recuperáveis.
4. Interfaces devem ser responsivas, acessíveis e apresentar estados, validações e erros compreensíveis.

## Registro de decisões técnicas

Uma decisão concreta (por exemplo, estratégia de isolamento no banco, autenticação, precisão monetária, estados de pedido ou política de backup) deve ser registrada em um documento Markdown de decisão com contexto, alternativas, escolha, consequências, estado e data. As decisões ainda abertas constam em [plano do MVP](../plan/mvp.md); não presumir uma escolha técnica a partir destes princípios.
