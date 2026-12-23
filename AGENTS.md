# AGENTS.md — Projeto OGG / microjogo 1 (contexto pro Codex)

Leia este arquivo e `docs/CONCEPT.md` antes de qualquer tarefa.
Este documento é autossuficiente: não depende de nenhuma conversa anterior.

## Quem é o Gabriel

- Brasileiro morando no Japão, desenvolvedor backend/IA profissional.
- Mexeu um pouco com Unity; iniciante em jogos, não em programação.
- Objetivo: ingressar na indústria de jogos. Este é o microjogo 1 de 2–3
  microjogos completos e publicados (Fase 1), antes do jogo de portfólio.
- Idioma de trabalho: português (pt-BR). Código e commits em inglês.
  **In-game em inglês** (Gabriel, 2026-12-23): placas, UI, diálogos e
  prompts — ex.: HOME / CAFÉ / BETTING / JEWELLERY / CHURCH,
  "E — Enter · 1 block". Documentos de trabalho seguem em pt-BR.

## Regras de trabalho (inegociáveis)

1. **Conceito primeiro — já aprovado:** status (2026-12-22): codinome
   **Projeto OGG** (não "Sete Dias"); ferramentas APROVADAS
   (`docs/TOOLS.md`); jogo narrativo 2D em cidade pequena com névoa,
   culpa como mecânica, sem ação/dash (o "Desvia!" de arena foi
   descartado), contra-chantagem como defesa (não aumenta culpa), dia
   em blocos de tempo, confissão sempre disponível sem medidor/barrinha
   de culpa (culpa aparece no estado mental dele). **V1 aprovada: arco
   de 3 dias** (primeira testemunha, o apostador), expandir depois para
   4 pessoas / 7 dias. Prazo aprovado: 29/jun à noite → 2/jul às 20h,
   8 blocos livres. Abertura na igreja (ele tenta confessar pela alma;
   o apostador o cerca e impõe o prazo). Joalheiro é pressão secundária
   da v1 (reconhece as joias, pede um serviço, uma vez) — não é uma
   quinta pessoa. Interface estilo Persona (data/hora + prazo como
   pensamento dele), sem barrinha de culpa. Ler também
   `docs/V1-TRAVADA.md` (lista fechada da v1 — TRAVADA por Gabriel
   em 2026-12-23; ideia nova só substituindo algo, nunca somando),
   `docs/MAPA-CONSEQUENCIAS.md`, `docs/MAPA-FUNCIONAL.md` (base de
   trabalho), `docs/DIRECAO-VISUAL.md`, `docs/FICHAS-PERSONAGENS.md`
   (base FECHADA 2026-12-23: vítima Eleanor "Nell" Hart aprovada;
   roubo era pro tratamento da irmã, revelado só por bilhete da mãe
   encontrável; serviço do joalheiro = cobrador de "proteção";
   mecânica de matar = processo meio/oportunidade/ocultar, nunca
   prompt "deseja matar?", com dicas como pensamento do protagonista
   indicando onde pode haver arma; level design disso só depois do
   jogo em andamento), `docs/AGENTES.md` e
   `docs/ROADMAP.md`. **Formato do mapa fechado (2026-12-23):** rua
   horizontal lateral + interiores em cenas fixas (E na porta);
   contínua sem corte é evolução pós-v1; top-down descartado.
   Setup é do zero (PC do Gabriel será formatado): Unity Hub/LTS com
   módulo WebGL primeiro, depois VS Code e Git.
2. **Codex implementa, Gabriel dirige e audita** (decidido 2026-12-22):
   tarefas pequenas e verificáveis, explicação do porquê de cada sistema.
   Gabriel aprova antes de codar e confere o resultado — sem código mágico.
3. **Tarefas pequenas:** uma mecânica/sistema por vez, escopo fechado,
   seguindo `docs/BACKLOG.md`. Ideia nova vai pra lista, não pro jogo.
4. **Explicar antes/depois:** toda mudança relevante com explicação curta
   do porquê, em pt-BR.
5. **Simples vence esperto:** sem pacote/arquitetura complexa sem
   necessidade demonstrada pelo tamanho do projeto.
6. **Commits pequenos e frequentes**, mensagens claras em inglês.
7. **Nunca publicar** (GitHub/itch.io) nem enviar nada sem aprovação
   explícita do Gabriel. Nenhum segredo (chave/token) no repositório.
8. **Escopo travado:** o que está fora em CONCEPT.md continua fora.
   Terminar é a habilidade sendo treinada.
9. **Registrar toda modificação** (Gabriel, 2026-12-23): toda decisão
   ou mudança relevante entra em `docs/DECISOES.md` no mesmo commit —
   data, o que mudou, por quê, quem aprovou e arquivos afetados.
   Decisão substituída não se apaga: marca-se como substituída, com
   link pra nova. É assim que o contexto fica no git, não na conversa.
10. **Validar regras novas antes de implementar** (Gabriel, 2026-12-23):
   antes de qualquer implementação, Merlin e Codex releem AGENTS.md e
   docs/DECISOES.md e conferem se há regra/decisão nova desde a última
   sessão. Regra nova vence hábito antigo; conflito = parar e perguntar
   ao Gabriel antes de codar.

11. **Checkpoints** (Gabriel, 2026-12-23). Leia `docs/CHECKPOINTS.md` ao
    retomar e confira o estado real. Atualize o arquivo após cada etapa
    validada e antes de pausar. Registre objetivo, progresso, alterações,
    validações, pendências e próxima ação. Preserve o histórico no Git,
    sem dados sensíveis. Inclua o checkpoint no commit da tarefa.

12. **Uso de tokens** (Gabriel, 2026-12-23).
    - Retome pelo checkpoint e pelo diff. Leia os trechos relevantes e
      consulte especialistas com perguntas delimitadas.
    - Guarde logs de execução em arquivo fora do Git. Traga ao contexto
      o resumo, o código de saída e o primeiro erro relevante com contexto.
      Leia mais quando o diagnóstico exigir.
    - Reaproveite o build WebGL validado se código, assets e configurações
      que afetam a execução continuarem iguais. Após corrigir, repita primeiro
      o teste que falhou. Ao fechar um marco jogável, valide no navegador
      o percurso afetado de ponta a ponta.
    - Registre no checkpoint quantos builds rodaram e por quê. Anote
      tokens por etapa se a contagem estiver disponível. Use o painel de
      uso do Codex para acompanhar a cota do plano.

13. **Divisão de responsabilidades** (Gabriel, 2026-12-23): Codex monta
   a build e faz testes de regressão; Gabriel passa o zip ao Merlin;
   Merlin publica no itch.io (publisher), testa a build publicada e
   verifica com os agentes; sugestões de melhoria são discutidas com
   Gabriel e NADA é implementado sem aprovação dele.

14. **Validação independente por build** (Gabriel, 2026-12-23).
   Antes de entregar cada build jogável, agentes dedicados à validação
   revisam o pacote ou evidências da execução. QA roda regressão, Unity
   revisa riscos técnicos e UX ou design revisa as mudanças visíveis.
   Registre resultado, bloqueios e aceite humano ainda pendente no checkpoint.
   Revalide falhas após corrigir. Merlin mantém o aceite publicado da regra 13.

## Convenções técnicas

- Engine: Unity LTS (Unity Hub), C#. Builds: WebGL (itch.io) e Windows.
- Editor: VS Code + extensão Unity da Microsoft.
- Git + GitHub, `.gitignore` padrão de Unity. Repo público (portfólio).
- Arte/som: formas simples e assets gratuitos de um estilo só
  (ex.: Kenney, conferindo licença). Legibilidade acima de beleza.
- Backend (trilha paralela): ver `docs/BACKEND-TRACK.md`. Só entra depois
  que o jogo estiver jogável e publicado na versão local.

## Definição de pronto do projeto

- [ ] Jogo jogável do início a um final, com menu, save local e som;
      matar tem consequência visível no sistema (culpa como mecânica)
- [ ] Build WebGL publicada no itch.io (capa, GIF, controles na página)
- [ ] Repo público no GitHub com README de vitrine
- [ ] Registro agregado de escolhas/finais funcionando (trilha backend)
- [ ] Devlog curto + postmortem (estimativa × tempo real, cortes e porquês)

- Agentes do projeto: especificação em `docs/AGENTES.md` — criar os agentes e consultar nos momentos indicados; pesquisar boas práticas atuais de cada papel antes de defini-los.
