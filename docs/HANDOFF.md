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
- **Próximo passo** — Retomar pelo checkout aprovado; escolher perfil econômico/Sol conforme [MODELOS.md](MODELOS.md), sem Astra sem autorização. Medir as próximas três entregas e seguir [UNITY-CLOUD.md](UNITY-CLOUD.md). Itens 1–2 integrados; item 3 (testes C# puros), piloto oficial da CLI/Pipeline e PixelLab ficam pendentes de autorização; não bloqueiam o roadmap. Verificar ZIP/itch.io e aceite humano conforme backlog.

- **Visual da igreja** — referência conceitual aprovada em
  [DIRECAO-VISUAL.md](DIRECAO-VISUAL.md). Frank atrás de Adam em bancos
  consecutivos (substitui banco ao lado); concept específica do diálogo e
  validação visual na escala real pendentes. Sem alteração da prioridade do M1.

- **Pipeline de produção** — seguir [PIPELINE-PRODUCAO.md](PIPELINE-PRODUCAO.md) nas tarefas autorizadas de cena/arte/áudio e NPCs; prática aprovada, não novo escopo ou instalação. Sem alteração no runtime.

- **Continuidade da abertura** — chantagem de Frank oportunista, não planejada;
  relógio do protótipo descartado. Ver FICHAS-PERSONAGENS e DECISOES.
  Abertura ~05h; confirmar data (proposta 30/jun, crime 29/jun à noite),
  texto literal e revisão das pistas antes de alterar runtime. Prazo e 8
  blocos preservados. Build M1 permanece como protótipo validado.

| Onde | Trabalho adequado |
|---|---|
| ChatGPT via GitHub, com acesso ao repositório | Decisões, escopo, roteiro em Markdown, roadmap, backlog, handoff, licença e crédito, revisão de diffs e triagem. Pode preparar uma proposta sem atestar que ela roda no Unity. |
| Cloud com Unity 6000.7.1f1 e licença válida | Alterações de cenas, prefabs e assets com os respectivos metadados, importação, referências, testes do Editor e geração de nova build. Mudanças em dados de diálogo consumidos pelo runtime também precisam de validação. |
| Cloud com Chromium, sem abrir o Unity | Regressão e capturas de um ZIP validado, desde que o hash corresponda ao pacote revisado. |
| Merlin no itch.io | Publicação autorizada e aceite do pacote hospedado. |

Use [CHECKPOINTS.md](CHECKPOINTS.md) para histórico, [DECISOES.md](DECISOES.md)
para aprovações, [ROADMAP.md](ROADMAP.md) para marcos e [BACKLOG.md](BACKLOG.md)
para tarefas em aberto.
