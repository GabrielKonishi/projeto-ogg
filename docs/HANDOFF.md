# Retomada atual do Projeto OGG

- **Base jogável** — M1 revisado, commit `3cf2fb3`. QA anterior passou nas
  duas rotas. Aceite humano de 2 de 3 jogadores em 30 s e teste publicado
  pelo Merlin seguem pendentes. O playtest humano não bloqueia a
  implementação e deve ocorrer antes do lançamento monetizado.
- **Artefatos** — Cloud, `/workspace/Projeto-OGG-M1-Revisado-WebGL.zip`,
  `/workspace/Projeto-OGG-M1-Revisado.mp4` e
  `/workspace/Projeto-OGG-M1-rev-regressao.txt`. ZIP SHA-256
  `448867428e97e728ac4b963bf63b7d8b0fbd0b0c0a5c9cca61dc8d4e1bd9df03`.
  A versão hospedada no itch.io ainda precisa ser confirmada.
- **Integração** — Branch local `integration/ogg-handoff-webgl`. Preservação
  do M1 em `backup/cloud-m1-3cf2fb3`. Gabriel aprova antes de qualquer push.
- **Próximo passo** — Revisar os itens 1 e 2. Item 3, novos MCPs e
  instalações ficam adiados. Seguir a prioridade do AGENTS e da V1 travada.

| Onde | Trabalho adequado |
|---|---|
| ChatGPT via GitHub, com acesso ao repositório | Decisões, escopo, roteiro em Markdown, roadmap, backlog, handoff, licença e crédito, revisão de diffs e triagem. Pode preparar uma proposta sem atestar que ela roda no Unity. |
| Cloud com Unity 6000.7.1f1 e licença válida | Alterações de cenas, prefabs e assets com os respectivos metadados, importação, referências, testes do Editor e geração de nova build. Mudanças em dados de diálogo consumidos pelo runtime também precisam de validação. |
| Cloud com Chromium, sem abrir o Unity | Regressão e capturas de um ZIP validado, desde que o hash corresponda ao pacote revisado. |
| Merlin no itch.io | Publicação autorizada e aceite do pacote hospedado. |

Use [CHECKPOINTS.md](CHECKPOINTS.md) para histórico, [DECISOES.md](DECISOES.md)
para aprovações, [ROADMAP.md](ROADMAP.md) para marcos e [BACKLOG.md](BACKLOG.md)
para tarefas em aberto.
