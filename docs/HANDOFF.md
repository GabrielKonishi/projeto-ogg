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
- **Integração** — PR #1 merged na main em `f7bcef7`; conteúdo da branch integrada conferido sem diferenças. Sincronizar o checkout Cloud preservando mudanças locais.
- **Próximo passo** — Retomar pela main, seguir [MODELOS.md](MODELOS.md) e [UNITY-CLOUD.md](UNITY-CLOUD.md) sob demanda. Itens 1–2 integrados; item 3 (testes C# puros), piloto oficial da CLI/Pipeline e PixelLab ficam pendentes de autorização; não bloqueiam o roadmap. Verificar ZIP/itch.io e aceite humano conforme backlog.

| Onde | Trabalho adequado |
|---|---|
| ChatGPT via GitHub, com acesso ao repositório | Decisões, escopo, roteiro em Markdown, roadmap, backlog, handoff, licença e crédito, revisão de diffs e triagem. Pode preparar uma proposta sem atestar que ela roda no Unity. |
| Cloud com Unity 6000.7.1f1 e licença válida | Alterações de cenas, prefabs e assets com os respectivos metadados, importação, referências, testes do Editor e geração de nova build. Mudanças em dados de diálogo consumidos pelo runtime também precisam de validação. |
| Cloud com Chromium, sem abrir o Unity | Regressão e capturas de um ZIP validado, desde que o hash corresponda ao pacote revisado. |
| Merlin no itch.io | Publicação autorizada e aceite do pacote hospedado. |

Use [CHECKPOINTS.md](CHECKPOINTS.md) para histórico, [DECISOES.md](DECISOES.md)
para aprovações, [ROADMAP.md](ROADMAP.md) para marcos e [BACKLOG.md](BACKLOG.md)
para tarefas em aberto.
