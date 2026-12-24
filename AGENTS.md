# AGENTS.md — Projeto OGG
Gabriel dirige/audita; Codex implementa. PT-BR no trabalho; código, commits e jogo em inglês. Unity LTS URP 2D/C#, WebGL+Windows, VS Code, Git público. Simples e legível > sofisticado. Gabriel: brasileiro no Japão, backend/IA, iniciante em jogos; objetivo indústria JP/EUA.

## Retomada
- Ler este arquivo e docs/HANDOFF.md; conferir branch, HEAD, git status e diff de AGENTS/DECISOES desde a última revisão conhecida. Sem baseline, verificar decisões pertinentes; conflito = parar e perguntar. Preservar mudanças locais.
- Uma sessão/executor por etapa aprovada. Contexto mínimo: consultar apenas trechos/diffs relevantes; não reler histórico inteiro. Procedimento de modelos em docs/MODELOS.md; Unity em docs/UNITY-CLOUD.md; revisores em docs/AGENTES.md.
- Sol Low/Light é padrão para implementação localizada; aumentar para Medium se necessário. Luna/equivalente para trabalho mecânico. Astra/full caro e Fast/Ultrafast só com autorização explícita por tarefa. Se não puder selecionar o perfil, informar Gabriel antes de prosseguir com perfil caro.

## Regras
1. V1 travada: ideia nova só substitui outra. Sem dash/ação ou medidor de culpa; confissão sempre disponível; contra-chantagem não aumenta culpa. Prazo 2/jul 20h, 8 blocos; data da abertura em revisão (HANDOFF). Rua horizontal + interiores fixos (E na porta). Conceito e escopo: docs/CONCEPT.md e V1-TRAVADA.md.
2. Tarefa pequena, escopo e aceite aprovados antes de codar. Explicar porquê antes/depois, curto. Sem refatorar fora do escopo; máx. 2 ciclos de correção por etapa. Bloqueio restante: checkpoint e decisão humana.
3. Commits pequenos; sem segredos; nunca enviar/publicar sem aprovação. Registrar alteração/decisão em docs/DECISOES.md (substituída marcada, não apagada) e checkpoint validado em docs/CHECKPOINTS.md no mesmo commit; atualizar HANDOFF com estado atual, pendências e próxima ação. Sincronizar checkpoints no GitHub na branch autorizada.
4. Codex faz build+regressão; Gabriel passa ZIP; Merlin publica/testa no itch.io. Validação independente por build cobre regressão, riscos Unity e UX/design visível (ver docs/AGENTES.md); playtest humano pendente não bloqueia implementação, obrigatório antes do lançamento monetizado.
5. Prioridade: gameplay consequência > visual mínimo > história nova (congelada até M1 provado). PixelLab MCP só personagem/animação/retrato; pose aprovada antes de animar, um por vez, rejeitar silhueta endireitada. Cenário pintado em camadas, nunca tileset; blockout antes da arte final, modularizar só o necessário, reutilizar animações. NPCs reagem às flags existentes, atmosfera/áudio discretos. Visual mínimo: Volume URP global, cinza-marrom, Adam curvado sem vermelho, UI compacta sem PLACEHOLDER.
6. Unity: preferir CLI + Pipeline no Editor ativo para iterações, batchmode agrupado para ações isoladas e edição direta quando mais simples para C#. Reutilizar Editor e cache. Builds e regressões usam o runner existente. Conferir licença e estado de adoção em docs/UNITY-CLOUD.md antes de abrir Unity no Cloud ou Windows.
7. Instalações de ferramentas, MCPs, skills e dependências exigem aprovação e benefício demonstrável.

## Referências sob demanda
- Mapa: docs/MAPA-FUNCIONAL.md, MAPA-NOS.md; arte: docs/DIRECAO-VISUAL.md, FICHAS-PERSONAGENS.md, ASSETS.md, PIPELINE-PRODUCAO.md.
- Marcos/tarefas: docs/ROADMAP.md, BACKLOG.md. Backend: docs/BACKEND-TRACK.md (só depois do jogo local publicado).
