# Retomada atual do Projeto Mercy

- **Base jogável** — M1 revisado, commit `3cf2fb3`. QA anterior passou nas
  duas rotas. Aceite humano de 2 de 3 jogadores em 30 s e teste publicado
  pelo Merlin seguem pendentes. O playtest humano não bloqueia a
  implementação e deve ocorrer antes do lançamento monetizado.
- **Artefatos** — Cloud, `/workspace/Projeto-OGG-M1-Revisado-WebGL.zip`,
  `/workspace/Projeto-OGG-M1-Revisado.mp4` e
  `/workspace/Projeto-OGG-M1-rev-regressao.txt`. ZIP SHA-256
  `448867428e97e728ac4b963bf63b7d8b0fbd0b0c0a5c9cca61dc8d4e1bd9df03`.
  A versão hospedada no itch.io ainda precisa ser confirmada.
- **Integração** — Cloud: diretrizes de eficiência `74f4eb2` integradas na main local pelo merge `1238256`, preservando a base Mercy `92066e9`. Push pendente de autorização.
- **Direção Mercy** — Misericórdia como tema central. Adam e Frank
  têm associações aprovadas e Padre Gustav e dono do bar são contrapontos.
  Câmera 2D lateral, composição e profundidade em camadas. Igreja gratuita,
  reflexão condicionada, bloquinho de fatos e confissão distinta. Ver
  [CONCEPT.md](CONCEPT.md) e [DIRECAO-VISUAL.md](DIRECAO-VISUAL.md).
- **Pilares de Mercy** — Culpa, discernimento, consequências e transformação
  progressiva de Adam. Pecados como fundo narrativo. Culpa, discernimento
  e dessensibilização distintos. Discernimento baixo fora do arco inicial
  de Frank. Implementação completa adiada.
- **Operação** — Aplicar [MODELOS.md](MODELOS.md) e [UNITY-CLOUD.md](UNITY-CLOUD.md). Medir as próximas três entregas comparáveis. Não usar Astra sem autorização.
- **Visual da igreja** — Blockout aprovado para execução e já validado em
  960×540 e 640×480. ZIP conferido em
  `/workspace/scratch/mercy-church/build-final/webgl.zip`. Frank está atrás
  de Adam em bancos consecutivos. Capturas em `/workspace/scratch/mercy-church` e hash em
  [CHECKPOINTS.md](CHECKPOINTS.md).
- **PixelLab** — MCP oficial configurado fora do Git e autenticado no
  Cloud atual por segredo de ambiente. `get_balance` e `search_help`
  validados; persistência em instância nova pendente.
- **Próximo passo** — Avaliar capturas e aprovar o piloto de consistência
  de Adam sentado, em pé e caminhando, com atenção ao contraste em
  640×480. Geração e troca de assets aguardam aprovação. Pista substituta
  do relógio, calendário e falas seguem em aberto. Investigação, reflexão
  e confissão continuam no [slice proposto](SLICE-MERCY.md). Item 3 da
  auditoria aguarda autorização.

- **CLI/Pipeline** — Validação Cloud concluída. Reabertura com cache de
  17,8 s na revisão corrigida, leitura via CLI e árvore do jogo limpa.
  ZIP WebGL oficial de `03cc4f6` passou nas duas rotas e na revisão
  independente. Próxima implementação volta à revisão das poses de Adam
  e do contraste em 640×480. Assets novos seguem sujeitos à aprovação.
  Medir tokens nas próximas três implementações comparáveis quando
  houver telemetria. [Fluxo e benchmark](UNITY-CLOUD.md)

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
