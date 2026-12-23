# AGENTS.md — Projeto OGG (contexto pro Codex)
Leia este arquivo ao retomar. Detalhe mora nos docs — leia só o relevante à tarefa.
Gabriel: brasileiro no Japão, backend/IA, iniciante em jogos. Objetivo: indústria de jogos JP/EUA.
Trabalho em pt-BR; código/commits/in-game em inglês.

## Ponteiros (ler sob demanda)
- Conceito/escopo: docs/CONCEPT.md · V1 travada: docs/V1-TRAVADA.md
- Mapa: docs/MAPA-FUNCIONAL.md · Nós: docs/MAPA-NOS.md · Visual: docs/DIRECAO-VISUAL.md · Fichas: docs/FICHAS-PERSONAGENS.md
- Retomada: docs/HANDOFF.md · Roadmap: docs/ROADMAP.md · Histórico: docs/CHECKPOINTS.md · Assets: docs/ASSETS.md
- Decisões: docs/DECISOES.md (só diff desde o último commit visto)
- Agentes: docs/AGENTES.md · Backend: docs/BACKEND-TRACK.md (só após jogo local publicado)

## Regras inegociáveis
1. Conceito aprovado e v1 travada: ideia nova só substituindo algo. Sem dash/ação, sem medidor de culpa, confessar sempre disponível, contra-chantagem não aumenta culpa. Prazo 29/jun noite → 2/jul 20h, 8 blocos. Rua horizontal + interiores fixos (E na porta).
2. Codex implementa, Gabriel dirige/audita. Tarefa pequena, escopo fechado, aprovar antes de codar.
3. Explicar porquê antes/depois, curto, pt-BR. Simples vence esperto.
4. Commits pequenos, inglês. Nunca publicar/enviar sem aprovação do Gabriel. Sem segredos no repo.
5. Registrar decisão/mudança em DECISOES.md no mesmo commit; substituída marcada, não apagada.
6. Validar regras novas por git diff de AGENTS/DECISOES desde o último commit visto; conflito = parar e perguntar.
7. Checkpoint: retomar pelo HANDOFF e registrar eventos validados no histórico no mesmo commit.
8. Tokens: retomar por checkpoint+diff; ler trechos, não arquivos inteiros; logs fora do Git, trazer resumo+exit+primeiro erro; reaproveitar build validado se nada relevante mudou; repetir primeiro teste que falhou; registrar builds/tokens se disponível.
9. Responsabilidades: Codex build+regressão; Gabriel passa zip; Merlin publica itch.io, testa e verifica com agentes; nada implementa sem aprovação do Gabriel.
10. Validação independente por build: QA regressão, Unity riscos, UX/design visível; registrar no checkpoint. Playtest humano pendente não bloqueia implementação e deve ocorrer antes do lançamento monetizado.
11. Eficiência: uma sessão por etapa (retomar do checkpoint, não da conversa); subagente só com escopo fechado e retorno curto; script de regressão devolve PASS/FAIL+primeiro erro; modelo: mini (gpt-5.4-mini ou equivalente) implementação mecânica/teste/docs/subagente; full só arquitetura/debug difícil/design; reasoning alto só full; fast mode proibido sem Gabriel pedir.

12. Prioridade: gameplay consequência > visual mínimo > história nova (congelada até M1 provado). Máx 2 ciclos correção/etapa.
13. PixelLab MCP só personagem/animação/retrato: pose aprovada antes animar, 1 por vez, rejeitar silhueta endireitada. Cenário pintado em camadas, nunca tileset. Visual mínimo: Volume URP global, paleta cinza-marrom, Adam curvado sem vermelho, UI compacta sem PLACEHOLDER.

14. Skill token-saver-codex: regra remota de instalação e uso preservada no histórico. Instalações de tooling adiadas enquanto os itens 1 e 2 da auditoria são validados.

## Técnico
Unity LTS URP 2D, C#, WebGL+Windows. VS Code. Git público. Arte simples gratuita, legibilidade > beleza.
