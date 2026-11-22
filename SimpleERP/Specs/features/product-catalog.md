# Feature: Catálogo de produtos

**Estado:** implementado no código, não validado contra todos os critérios de aceite.  
**Revisado em:** 2026-11-22.  
**Arquivos relacionados:** `Models/Produto.cs`, `Controllers/ProdutosController.cs`, `Views/Produtos/`, `Data/Context.cs`, `Migrations/`.

## Objetivo

Manter um cadastro básico de produtos que possa ser reutilizado por operações futuras de venda, compra e estoque.

## Escopo atual observado

- Propriedades: identificador, nome, valor, descrição e quantidade.
- Valor representado como `decimal` no modelo e `numeric` na migração PostgreSQL.
- Formulário de criação aceita fração decimal com passo de 0,01.
- Existem telas de listagem, criação, edição, detalhes e exclusão.

O modelo atual não associa produto a uma empresa. Isso precisa ser resolvido antes de declarar o catálogo pronto para uso multiempresa.

## Requisitos

| ID | Requisito | Estado |
|---|---|---|
| PROD-001 | O usuário autorizado pode consultar produtos cadastrados. | Implementado no código; validação pendente |
| PROD-002 | O usuário autorizado pode criar, editar, consultar detalhes e excluir um produto. | Implementado no código; validação pendente |
| PROD-003 | O valor permite casas decimais para representar preço. | Implementado no formulário e modelo; precisão de banco/validação a definir |
| PROD-004 | Produto pertence à empresa apropriada e não pode ser acessado por outra empresa. | Pendente; depende da fundação multiempresa |
| PROD-005 | Campos, limites, moeda e regras de exclusão são validados no servidor. | Pendente de definição e validação |

## Regras em aberto

- Nome obrigatório, limites de tamanho e tratamento de duplicidade.
- Precisão e escala monetária no banco; o formulário atual sugere duas casas, mas a coluna `numeric` não fixa essa escala.
- Valor zero/negativo permitido ou não.
- Quantidade inicial, estoque negativo e separação entre cadastro de produto e saldo movimentável.
- Exclusão física versus inativação quando houver histórico de vendas/compras.
- Código/SKU, unidade de medida, categoria e produto versus serviço.
- Associação à empresa e eventual disponibilidade compartilhada entre unidades.

## Critérios de aceite propostos

- Formulário apresenta rótulos, validações e mensagens de erro compreensíveis.
- Valores monetários decimais são persistidos e recuperados sem perda de precisão definida pelo negócio.
- Nenhuma operação pode ler, alterar ou excluir um produto fora do escopo autorizado.
- Produto referenciado em operação histórica não desaparece de forma que quebre a rastreabilidade.
- Listagem apresenta os dados de forma legível nos temas claro e escuro.

## Evidência de validação

Nenhum teste de aceitação foi executado durante a criação desta especificação. Marcar como validado apenas depois de verificar os cenários e registrar a evidência.
