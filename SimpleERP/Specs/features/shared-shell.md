# Feature: Shell visual global

**Estado:** implementado no código; comportamento deve ser validado em navegadores e tamanhos suportados.  
**Revisado em:** 2026-11-22.  
**Arquivos relacionados:** `Views/Shared/_Layout.cshtml`, `_Sidebar.cshtml`, `_Topbar.cshtml`, `_Footer.cshtml`, `wwwroot/css/site.css`, `wwwroot/js/site.js`.

## Objetivo

Oferecer navegação e estrutura visual consistentes em todas as páginas autenticadas do ERP.

## Componentes existentes

- Sidebar com marca e links para Painel, Produtos e Usuários.
- Topbar com botão de menu, alternância de tema, pesquisa, notificações, perfil e título da página.
- Área principal para renderizar cada view.
- Footer com informação institucional e privacidade.
- Paleta clara/escura baseada em variáveis CSS; preferência de tema persistida no navegador.
- Comportamento responsivo da sidebar, com alternância e backdrop em viewport móvel.

Os botões de pesquisa, notificações e perfil são apenas visuais até que requisitos e destinos sejam definidos.

## Requisitos

| ID | Requisito | Estado |
|---|---|---|
| SHELL-001 | Todas as páginas principais compartilham sidebar, topbar, conteúdo e footer. | Implementado no código |
| SHELL-002 | Menu pode ser aberto/recolhido em desktop e aberto/fechado em viewport móvel. | Implementado no código; validação pendente |
| SHELL-003 | Alternância claro/escuro atualiza a paleta e persiste a escolha no navegador. | Implementado no código; validação pendente |
| SHELL-004 | Navegação indica a seção atual. | Implementado no código para rotas existentes |
| SHELL-005 | Controles têm nomes acessíveis e foco visível por teclado. | Requer revisão de acessibilidade |
| SHELL-006 | Layout mantém contraste legível em ambos os temas, inclusive tabelas e formulários. | Em correção/validação conforme feedback visual |

## Critérios de aceite propostos

- Sidebar e topbar permanecem utilizáveis em desktop e viewport móvel.
- Estado expandido/recolhido do menu é exposto corretamente a tecnologias assistivas.
- A escolha de tema persiste após navegação e recarga da página.
- Texto, tabelas, formulários, links, estados hover/ativo e foco atendem contraste legível nos dois temas.
- Cada controle da topbar realiza a ação anunciada; controles ainda sem ação devem ser identificados como itens pendentes de produto.

## Evidência de validação

Há feedback visual do usuário de que textos de tabela no tema escuro ficaram ilegíveis. A correção precisa ser verificada na tela real; a presença de variáveis de cor no CSS, por si só, não comprova o critério de contraste.
