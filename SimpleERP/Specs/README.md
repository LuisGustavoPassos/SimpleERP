# Especificações do SimpleERP

Use esta pasta para registrar requisitos verificáveis antes e durante a implementação. `docs/` contém visão, contexto e roadmap; `Specs/` descreve critérios de comportamento e decisões de implementação por área.

## Estrutura

- `constitution/`: princípios duradouros do produto e regras arquiteturais.
- `plan/`: recorte do MVP, fases, decisões ainda abertas e mapeamento de referências de módulos.
- `features/`: especificações de funcionalidades, cada uma com estado, escopo, requisitos e critérios de aceite.

## Estados permitidos

- **Proposto:** sugestão ainda não aprovada pelo responsável pelo produto.
- **Aprovado:** escopo confirmado; implementação pode ser planejada.
- **Em implementação:** trabalho iniciado, ainda sem aceite completo.
- **Implementado, não validado:** código correspondente existe, mas critérios não foram verificados.
- **Validado:** critérios de aceite verificados e evidência registrada.
- **Adiado / Fora do escopo:** decisão de prioridade registrada.

Não confundir presença de uma tela com validação funcional. Requisitos marcados como propostos não são decisões definitivas.

## Modelo de uma especificação de feature

1. Nome, estado, data de revisão e relação com outras especificações.
2. Objetivo e perfis envolvidos.
3. Escopo e exclusões.
4. Requisitos identificados de forma estável (ex.: `PROD-001`).
5. Regras de negócio, validações e autorização.
6. Estados/fluxos relevantes.
7. Critérios de aceite observáveis.
8. Dependências, riscos e decisões pendentes.
9. Evidência e estado de validação.

Ao alterar um requisito, preserve o ID se o significado continuar o mesmo. Se o significado mudar, registre a mudança e crie um novo ID quando necessário.
