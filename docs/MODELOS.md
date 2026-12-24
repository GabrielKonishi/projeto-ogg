# Modelos e eficiência no Codex — OGG

Revisão: 2026-12-24. Aplicar por tarefa; ainda sem benchmark próprio. O seletor pode variar por ambiente/conta; o agente não presume que consegue trocar seu modelo.

## Roteamento

| Trabalho | Preferência disponível | Esforço inicial / limite |
|---|---|---|
| Docs, handoff, edição mecânica, triagem e execução de testes conhecidos | GPT-6 Luna (ou equivalente econômico/mini) | Low/Light; não ampliar escopo |
| Implementar uma feature pequena em C#, testes novos, corrigir bug localizado | GPT-6.2 Sol | Low/Light; Medium se necessário |
| Debug de estado, persistência ou Unity entre sistemas | Sol | Medium; High apenas se diagnóstico focal justificar |
| Inspeção de screenshots, legibilidade, UI, manipulação visual do editor | GPT-6.1 Terra, se disponível | Medium; Sol com feedback visual é alternativa |
| Arquitetura delicada, visual/design complexo, falha persistente, revisão crítica de risco | GPT-6.3 Astra (ou full mais capaz) | Somente com autorização explícita por tarefa; alto esforço apenas quando justificado |

Standard por padrão. Astra/full de custo elevado e Fast/Ultrafast exigem autorização explícita para a tarefa, inclusive subagentes. Não usar Astra como fallback automático. Se Luna/Terra não estiver disponível, Sol com menor esforço apropriado; se a tarefa exigir perfil caro e o seletor não puder ser alterado, checkpoint e solicitar escolha a Gabriel. Escalar após observar falha concreta; respeitar limite de correções do AGENTS.md.

## Medir por entrega

Checkpoint: ID/commit base, perfil realmente selecionado (modelo/esforço/velocidade ou indisponível), duração, uso inicial/final ou créditos observáveis, chamadas, builds/replays, tentativas/revisões, resultado e aceite. Não somar agentes duas vezes, inventar métricas ou atribuir variação da conta a uma tarefa se houver uso simultâneo. Logs brutos fora do Git. Não confundir tokens/créditos/franquia.

Meta inicial: reduzir consumo por entrega aceita em 30%, não comprovada. Comparar próximas três tarefas semelhantes; não reimplementar só para medir. Ensaio controlado apenas sob autorização (mesmo commit, briefing, critérios e ambiente). Revalidar tabela se seletor/preços mudarem. Retomada: AGENTS.md; revisores: docs/AGENTES.md; execução: UNITY-CLOUD.md.

## Evidência e limites

- A [seleção oficial de modelos da OpenAI](https://developers.openai.com/api/docs/guides/model-selection) recomenda Sol para trabalho geral, Luna para tarefas curtas, Terra para informação visual e Astra para problemas complexos.
- [Tabela de créditos do ChatGPT](https://help.openai.com/en/articles/12642688-chatgpt-rate-card-for-plus-pro-and-business), consultada nesta revisão: créditos por 1M de tokens (entrada não cacheada / cacheada / saída) em Standard: Luna 2,5 / 0,25 / 12,5; Terra 25 / 1,25 / 125; Sol 6.2 50 / 2,5 / 250; Astra 6.3 200 / 10 / 1.000. Astra tem tarifa unitária 4× Sol; Luna 1/20 na entrada não cacheada e saída. Isso **não** é custo por tarefa, conversão da franquia incluída, nem garantia de economia; revisar tabela e Settings → Usage quando necessário.
- [GameDevBench](https://github.com/waynchi/gamedevbench) / [projeto científico](https://waynechi.com/gamedevbench/): 333 tarefas de Godot, versões/condições específicas. Sol 6.1 xhigh 70,0%; Astra 6 high 68,8%; GPT-5.4 passou de 41,1% a 52,0% com feedback visual conforme o estudo. Não extrapolar ranking para Unity, versões atuais ou OGG. A lição transferível é observar o jogo e validar, não apenas compilar.
- [Arena Gaming](https://arena.ai/leaderboard/code/gaming): jogos web; útil para observar tendências visuais, não para escolher sozinho o modelo de Unity/C#.
- Vídeos comparativos pesquisados por descrições/capítulos indexados (não reprodução integral; acesso a transcrições recentes indisponível):
  - [Clearmud: GPT-6.2 Sol vs Astra, diferentes esforços](https://youtu.be/y3kaLaPAFLI) (20:33 comparações finais; demonstrações de jogos).
  - [Arena: Astra vs Sol](https://youtu.be/2viKnCdnnPY) (08:10 jogos, 21:22 tarefas cotidianas, 33:40 fechamento).
  - [Bijan Bowen: GPT-6.3 Astra](https://youtu.be/V8bwQmNM1Y8) (03:00 repo, 17:59 comparação com Opus, 26:26 NPCs).
  - [Jason Weimann: mesmo GDD, Sol vs Opus](https://youtu.be/dRUXJmdvfPQ) (0:31 e 2:32 playtests, 6:51 comparação). Um playtest qualitativo de duas implementações, não ensaio controlado.
  - [Jason Weimann: Claude vs Codex em Unity](https://youtu.be/8td3EagZoMM) (07:46 fluxo, 22:25 simplicidade, 28:41 Codex). Projetos distintos.
  - [Astra desenvolvendo jogo Unity por 39h](https://youtu.be/tvfLzNi_Xsw) (05:23 playtest, 08:37 problemas de QA, 12:38 código). Relato de experimento autônomo, não demonstra economia.
  - [Mythmatic: oito meses de Unity com Claude Code](https://youtu.be/GxZLC00yJ5g) (05:23 auditoria, 09:10 revisão, 10:03 redução de escopo). Fluxo qualitativo.
  - [The AI Team I Use to Build Games](https://youtu.be/hA4Eg-4nXgc) (20:14 vídeo, 22:23 scripts, 26:29 agentes).
- [MagmaDev](https://youtu.be/CZ1IU-SkgTE) (transcrição consultada na auditoria anterior): contexto permanente vs handoff (17:19), AGENTS compacto (19:07), simplicidade (20:06), erros visíveis (22:09) e UX (22:42). Não migrar para MonoGame. [OpenAI sobre skills leves](https://developers.openai.com/blog/rethinking-skills-and-prompts-for-gpt-6-astra) e [relato de automação excessiva](https://skyresonance.com/i-automated-my-entire-game-dev-workflow-it-wasnt-worth-it/) apoiam limitar ferramentas e agentes redundantes.

