# Especialidades e revisões — OGG

O executor aplica perspectivas relevantes como checklist, não como ordem de criar agentes. Pesquisa já feita não se repete; consultar fontes só para dúvida nova. Não inventar credenciais nem resultados. Um revisor independente pode acumular papéis; passar apenas objetivo, diff, evidências e critérios. Resposta curta: veredito, risco, teste/ação. Não repetir build, replay ou pesquisa já válidos. Gabriel decide escopo, gasto e publicação.

| Perspectiva | Quando usar | Foco |
|---|---|---|
| Unity/C# | Sistema novo ou diff técnico relevante | Arquitetura simples, referências, performance WebGL, riscos |
| QA | Critérios antes de codar; validação conforme impacto | Blocos, prazo, confissão, flags, regressão real |
| Player/crítico + UI/UX | Cena/tela nova ou mudança visível | Primeira impressão, clareza, escala, contraste, custo da ação |
| Game design + advogado do diabo | Mecânica ou decisão de escopo | Loop, dificuldade, consequências, cortes e riscos |
| Continuidade narrativa + psicologia | Personagem, diálogo, cadeia causal ou culpa | Quem sabe o quê, prazos, objetos, coerência mental e narrativa |
| Backend | Após publicação da V1 ou contrato que afete cliente | API, segurança, validação, testes de contrato |
| Marketing/literário | Marco que realmente exija | Página itch.io, roteiro |

## Quando delegar
- Padrão: nenhum subagente para docs, triagem, edição mecânica ou execução de testes existentes; executor usa checklist.
- Build entregável: manter revisão independente exigida pelo AGENTS.md. Um revisor independente cobre QA, Unity e UX conforme evidências reais; delegações adicionais só quando risco concreto exige especialidade distinta. QA automatizado pode ser reutilizado pelo revisor, não precisa ser reexecutado sem motivo.
- Se precisar de revisão independente e não houver revisor disponível, registrar pendência; não alegar independência nem aceitar build como revisada.
- Pesquisa paralela e revisões extras somente quando benefício supera custo. Modelo/esforço conforme MODELOS.md; nunca Astra por padrão. Sem múltiplos agentes editando mesma cena/asset.
- Player simulado não equivale a playtest humano. Preservar aceite humano e validação publicada previstos no AGENTS.
