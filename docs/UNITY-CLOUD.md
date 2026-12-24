# Unity no Codex Cloud — protocolo operacional

Revisão: 2026-12-24. OGG: Editor 6000.7.1f1, URP 17.7.0, projeto `game/`, saída WebGL. O fluxo batchmode/Linux foi validado no Cloud nos itens 1–2; a licença Personal em uma instância nova e as alternativas ainda não foram validadas. Nenhuma instalação é autorizada por este documento.

## Um caminho canônico

Use o runner versionado, não reinvente comandos a cada sessão. `scripts/webgl.py` faz lock por checkout, exige versão/inputs de jogo coerentes, escreve artefatos em diretório novo fora do Git, gera ZIP, manifesto (revisão, tree do jogo, Unity, target, hash), log e status. `WebBuild.Run` chama o teste de estado do Editor. Replay valida o ZIP e SHA-256 e usa navegador, sem Unity.

```sh
# Executar da raiz; UNITY aponta para Editor já instalado/licenciado.
python3 scripts/webgl.py build --unity "$UNITY" --out /workspace/scratch/ogg-build-<id>
# Usar ZIP e SHA-256 reais, do manifesto ou HANDOFF.
python3 scripts/webgl.py replay --archive "$ZIP" --sha256 "$ZIP_SHA256" --out /workspace/scratch/ogg-qa-<id>
```

Substituir <id> por identificador único de tarefa (não executar literalmente). Python 3.11+, Chromium, Playwright, NumPy, Pillow; conferir versões do README, não reinstalar o ambiente já funcional.

## Economizar chamadas e contexto
- Conferir ambiente apenas no início da etapa ou quando houver alteração/falha real. Preservar Library/cache e dependências válidas; nunca limpar/reimportar tudo por rotina. Não presumir persistência entre ambientes.
- Agrupar consultas e edições relacionadas; inspecionar somente objetos/propriedades/trechos necessários (evitar dump de YAML, hierarquia, arquivos gerados e logs completos). Preferir scripts/consultas determinísticas e resumir em uma chamada.
- Executar runner uma vez por conjunto de alterações que precise de build. Aguardar processo com intervalos razoáveis, sem polling excessivo ou reiniciar editor para checagens já concluídas. Retornar PASS/FAIL, exit, primeiro erro e caminho do log; ler mais só para diagnóstico.
- Antes de reconstruir, conferir manifesto (game_tree, Unity, target, perfil) e SHA-256 do ZIP. Reutilizar apenas artefato compatível e identificado; se input relevante mudou ou não for verificável, build nova. Não confundir artefato histórico com revisão atual.
- Capturas somente dos estados necessários; usar imagens reais existentes e vídeo só quando o aceite exigir. Não substituir validação visual exigida por relato textual.
- Um runner/editor por checkout; sem edição concorrente de cenas/prefabs. Não alterar .meta/GUID sem avaliar referências.

| Tipo de alteração | Validação mínima |
|---|---|
| Só documentação/processo | Diff, links e consistência; zero build; replay somente se objetivo inclui validar artefato |
| Regra C# pura | Testes focados, quando extração do item 3 for aprovada; atualmente GameStateCheck depende do Editor |
| Scripts/serialização/cena/asset/prefab que afetam player | Testes focados do Editor e build WebGL conforme impacto; validar referências/metadados |
| Inspeção visual ou QA de um ZIP existente | Replay por hash e capturas reais, sem refazer build; comparar escala/paleta/layout |
| Alteração que afeta as duas rotas, release ou marco | Replay nas duas resoluções, revisão técnica/UX independente e aceite humano conforme AGENTS |

O replay atual percorre rotas diferentes em 960×540 e 640×480; `--width 640` ou `--width 960` é teste focal, não regressão completa. Não declarar playtest humano concluído com base em QA automatizado. Capturas/MP4 são evidência de player real (batchmode -nographics não valida renderização/entrada). Repetir apenas o teste que falhou, mas rodar a cobertura necessária antes de aceitar a alteração. Limite de correções no AGENTS.md.

## Unity CLI oficial vs batchmode vs MCP

| Caminho | Decisão |
|---|---|
| Editor -batchmode + C# Editor scripts | Padrão confirmado. Reuse WebBuild.Run, GameStateCheck e runner. Manual oficial: [argumentos](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor), [Test Framework](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/running-tests/run-tests-from-command-line). |
| Unity CLI oficial | Opcional para inventário, gestão e diagnóstico de Editor/licença. Não é necessário reinstalar Unity, não substituir o runner validado. |
| CLI + com.unity.pipeline | Piloto somente se inspeções/aberturas frequentes forem gargalo. Operações via terminal no Editor ativo, comandos próprios para agrupar consultas/edições. |
| Unity MCP | Não instalar agora. Se agente não tiver shell, avaliar o modo MCP da própria CLI com ferramentas necessárias. Pacotes comunitários não foram testados. Não expor servidor do Editor ao público ou incluir ponte runtime em produção. |
| Plugin Unity para Codex | Skills oficiais seletivas se houver tarefa que se beneficie; verificar compatibilidade, custo de contexto e autorizar instalação. |

A [Unity recomenda comandos diretos](https://docs.unity.com/en-us/unity-cli/replace-mcp-server-unity-cli) para agentes com shell por menor custo de contexto/latência que o MCP; não há percentual medido no OGG. A depreciação refere-se ao MCP embutido em com.unity.ai.assistant, não a todos MCPs. O Pipeline local não fornece acesso remoto automático ao ChatGPT; serviços Unity Build Automation/Production Pipeline são separados, não contratar. Ver [CLI 1.0](https://unity.com/the-unity-cli-1.0-is-here), [plugin Codex](https://unity.com/blog/unity-plugin-codex), [segurança](https://docs.unity.com/en-us/unity-cli/unity-cli-security).

### Piloto CLI/Pipeline — bloqueado na licença

- Branch local `pilot/unity-pipeline`, base `eff9e7b`. CLI 1.0.1 do Hub aceitou
  `pipeline install --project-path <worktree>/game --version 1.2.0`. Só o
  manifesto mudou; resolução no Editor e arquivo de lock pendentes.
- O pré-aquecimento do batch de controle encerrou com código 198 em 4,154 s
  por falta de licença válida. `unity status` retornou 12 e nenhuma instância.
  O tempo mede a falha de ativação. Nenhuma operação de cena foi executada.
- Depois de restaurar a licença pelo fluxo oficial, retomar o controle sem
  o pacote no worktree e com o cache preservado. A sonda e o runner de
  medição estão no Cloud em `/workspace/scratch/ogg-pipeline`. Comparar
  `seed/edit/verify` em três inicializações, em um único batch e no Editor
  ativo. Validar cena reaberta, hierarquia, transform, ordenação de sprite,
  GUID referenciado e intensidade de Light2D.
- Na fase quente, usar `unity status --until-ready --project-path <worktree>/game`
  antes de consultar o catálogo filtrado. A CLI 1.0.1 não tem `unity eval`
  de nível superior. O Pipeline documenta `unity command script eval` para
  C# agrupado e `--result-only` na CLI limita a resposta. Medir tempos frio
  e quente, chamadas, bytes, importações e recargas observáveis. Manter
  servidor local, sem porta publicada. Confirmar PID único, estabilidade e
  saída equivalente antes de recomendar adoção. Preservar runner WebGL.

## Cloud e persistência

- Retomada pelo AGENTS.md. Conferir Unity 6000.7.1f1 e módulo WebGL, dependências e licença na sessão real quando necessário. Não compartilhar credenciais nem licenças em Git, logs, caches públicos ou checkpoints.
- Ambiente publicado vs Legacy: novas tarefas têm workspace próprio; alterações na tarefa não atualizam ambiente publicado automaticamente. Registrar setup reproduzível, versões, publicar configuração somente autorizada e testar cold-start separado. Legacy roda setup/maintenance/cache próprios; secrets têm escopo e não devem ser gravados. Fontes: [ambientes Cloud](https://learn.chatgpt.com/docs/environments/cloud-environments), [Legacy](https://learn.chatgpt.com/docs/environments/cloud-environment), [Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli).
- Login stale e licença Personal em instância limpa são risco aberto; sem licença, parar e registrar. Não copiar licença de uma máquina para outra, não dar bypass de certificado/termos, não contratar serviço. Cópia de ZIP/MP4 e manifesto fora do Git deve ter disponibilidade explícita; se ausente, não refazer sem necessidade ou autorização. Verificação de itch.io e playtest humano continuam distintos.
- PixelLab: ver AGENTS.md e PIPELINE-PRODUCAO.md; nenhuma instalação nesta etapa.

## Vídeos consultados

Descrições/capítulos, não reprodução integral. Para sintaxe/versão, prevalece documentação oficial.
- [Getting started with Unity CLI](https://youtu.be/EaEIynRqIHU) (1:14 arquitetura, 4:49 agentes, 5:42 MCP).
- [Automate Unity with CLI](https://youtu.be/Iruqwhn6w-o) (4:49 CLI, 37:03 game demo).
- [Unity CLI 1.0 and Unity Pipeline APIs](https://youtu.be/culEkDxK6dY) (0:59 plugins, 1:17 Editor).
- [Goldmetal: Unity CLI MCP with Codex](https://youtu.be/bwehk4gxBv0) (2:11 skills, 3:11 MCP, 6:43 desenvolvimento).
- [Nested Mango: Unity MCP vs Unity CLI vs Unity AI](https://youtu.be/cnmJdHH_QfE) (comparação conceitual, anterior à CLI 1.0).
