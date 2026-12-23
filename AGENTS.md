# AGENTS.md — Projeto OGG (contexto pro Codex)
Leia este arquivo ao retomar. Detalhe mora nos docs — leia só o relevante à tarefa.
Gabriel: brasileiro no Japão, backend/IA, iniciante em jogos. Objetivo: indústria de jogos JP/EUA.
Trabalho em pt-BR; código/commits/in-game em inglês.

## Ponteiros (ler sob demanda)
- Conceito/escopo: docs/CONCEPT.md · V1 travada: docs/V1-TRAVADA.md
- Mapa: docs/MAPA-FUNCIONAL.md · Nós: docs/MAPA-NOS.md · Visual: docs/DIRECAO-VISUAL.md · Fichas: docs/FICHAS-PERSONAGENS.md
- Retomada: docs/HANDOFF.md · Roadmap: docs/ROADMAP.md · Histórico: docs/CHECKPOINTS.md · Assets: docs/ASSETS.md
- Operação: docs/MODELOS.md (seleção/escalada) · docs/UNITY-CLOUD.md (build/testes/CLI) · docs/PIPELINE-PRODUCAO.md (arte, NPCs, áudio e aceite)
- Decisões: docs/DECISOES.md (só diff desde o último commit visto)
- Agentes: docs/AGENTES.md · Backend: docs/BACKEND-TRACK.md (só após jogo local publicado)

## Regras inegociáveis
1. Conceito aprovado e v1 travada: ideia nova só substituindo algo. Sem dash/ação, sem medidor de culpa, confessar sempre disponível, contra-chantagem não aumenta culpa. Prazo 2/jul 20h, 8 blocos; data da abertura em revisão, ver HANDOFF. Rua horizontal + interiores fixos (E na porta).
2. Codex implementa, Gabriel dirige/audita. Tarefa pequena, escopo fechado, aprovar antes de codar.
3. Explicar porquê antes/depois, curto, pt-BR. Simples vence esperto.
4. Commits pequenos, inglês. Nunca publicar/enviar sem aprovação do Gabriel. Sem segredos no repo.
5. Registrar decisão/mudança em DECISOES.md no mesmo commit; substituída marcada, não apagada.
6. Validar regras novas por git diff de AGENTS/DECISOES desde o último commit visto; conflito = parar e perguntar.
7. Checkpoint: retomar pelo HANDOFF e registrar eventos validados no histórico no mesmo commit.
8. Tokens: retomar por checkpoint+diff; ler trechos, não arquivos inteiros; logs fora do Git, trazer resumo+exit+primeiro erro; reaproveitar build validado se nada relevante mudou; repetir primeiro teste que falhou; registrar builds/tokens se disponível.
9. Responsabilidades: Codex build+regressão; Gabriel passa zip; Merlin publica itch.io, testa e verifica com agentes; nada implementa sem aprovação do Gabriel.
10. Validação independente por build: QA regressão, Unity riscos, UX/design visível; registrar no checkpoint. Playtest humano pendente não bloqueia implementação e deve ocorrer antes do lançamento monetizado.
11. Eficiência: uma sessão/executor por etapa, contexto por HANDOFF+diff. Usar perfil econômico para mecânica, Sol para implementação, full/visual sob demanda; selecionar/escalar por docs/MODELOS.md. Fast mode proibido sem pedido de Gabriel. Subagente só com benefício concreto e retorno curto; preservar revisão independente por build.

12. Prioridade: gameplay consequência > visual mínimo > história nova (congelada até M1 provado). Máx 2 ciclos correção/etapa.
13. PixelLab MCP só personagem/animação/retrato: pose aprovada antes animar, 1 por vez, rejeitar silhueta endireitada. Cenário pintado em camadas, nunca tileset; blockout antes da arte final, modularizar só o necessário, reutilizar animações; NPCs reagem às flags existentes, atmosfera/áudio discretos, ver PIPELINE-PRODUCAO. Visual mínimo: Volume URP global, paleta cinza-marrom, Adam curvado sem vermelho, UI compacta sem PLACEHOLDER.

14. Unity: runner batchmode e replay por hash são padrão (docs/UNITY-CLOUD.md); sem build para docs, testes proporcionais. CLI/Pipeline só piloto autorizado; MCPs e novas skills, inclusive token-saver, apenas com benefício medido e aprovação.

## Técnico
Unity LTS URP 2D, C#, WebGL+Windows. VS Code. Git público. Arte simples gratuita, legibilidade > beleza.
