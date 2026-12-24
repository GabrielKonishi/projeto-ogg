# Unity no Codex Cloud — protocolo operacional

Revisão: 2026-12-24. OGG: Editor 6000.7.1f1, URP 17.7.0, projeto `game/`, saída WebGL. O fluxo batchmode/Linux foi validado no Cloud nos itens 1–2; a licença Personal em uma instância nova e as alternativas ainda não foram validadas. Nenhuma instalação é autorizada por este documento.

## Build e regressão WebGL

Use o runner versionado. `scripts/webgl.py` faz lock por checkout, exige versão/inputs de jogo coerentes, escreve artefatos em diretório novo fora do Git, gera ZIP, manifesto (revisão, tree do jogo, Unity, target, hash), log e status. `WebBuild.Run` chama o teste de estado do Editor. Replay valida o ZIP e SHA-256 e usa navegador, sem Unity.

```sh
# Executar da raiz; UNITY aponta para Editor já instalado/licenciado.
python3 scripts/webgl.py build --unity "$UNITY" --out "$BUILD_OUT"
# Usar ZIP e SHA-256 reais, do manifesto ou HANDOFF.
python3 scripts/webgl.py replay --archive "$ZIP" --sha256 "$ZIP_SHA256" --out "$REPLAY_OUT"
```

Definir BUILD_OUT e REPLAY_OUT como diretórios novos fora do checkout. O runner usa Linux, Python 3.11+, Chromium, Playwright, NumPy e Pillow. No Windows, usar CLI e Editor licenciados para desenvolvimento e o runner no Cloud para a entrega WebGL.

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

## Fluxo de desenvolvimento

| Caminho | Decisão |
|---|---|
| Editor -batchmode + C# Editor scripts | Agrupar operações curtas e isoladas. Para builds e regressões, reusar WebBuild.Run, GameStateCheck e runner. Manual oficial: [argumentos](https://docs.unity.com/en-us/engine/6000.7/manual/unity-editor/command-line-arguments/editor), [Test Framework](https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/test-framework-introduction/running-tests/run-tests-from-command-line). |
| Unity CLI oficial | Inventário, gestão e diagnóstico da licença. |
| Edição direta C# | Preferir para programação quando for mais simples que emitir comandos ao Editor. |
| CLI + com.unity.pipeline | Preferencial para consultas e edições iterativas no mesmo Editor. Agrupar operações e manter a sessão ativa no checkout licenciado. |
| Unity MCP | Não instalar agora. Se agente não tiver shell, avaliar o modo MCP da própria CLI com ferramentas necessárias. Pacotes comunitários não foram testados. Não expor servidor do Editor ao público ou incluir ponte runtime em produção. |
| Plugin Unity para Codex | Skills oficiais seletivas se houver tarefa que se beneficie; verificar compatibilidade, custo de contexto e autorizar instalação. |

A [Unity recomenda comandos diretos](https://docs.unity.com/en-us/unity-cli/replace-mcp-server-unity-cli) para agentes com shell por menor custo de contexto/latência que o MCP; não há percentual medido no OGG. A depreciação refere-se ao MCP embutido em com.unity.ai.assistant, não a todos MCPs. O Pipeline local não fornece acesso remoto automático ao ChatGPT; serviços Unity Build Automation/Production Pipeline são separados, não contratar. Ver [CLI 1.0](https://unity.com/the-unity-cli-1.0-is-here), [plugin Codex](https://unity.com/blog/unity-plugin-codex), [segurança](https://docs.unity.com/en-us/unity-cli/unity-cli-security).

### CLI/Pipeline no Cloud e no Windows

- Referência `4a55dbf`, branch `pilot/unity-pipeline`. Usar Unity CLI 1.0.1,
  Editor 6000.7.1f1 e WebGL Build Support. Pipeline 1.2.0 fixado no
  manifesto e no lock. O Cloud foi validado no terminal gráfico licenciado;
  no Windows usar as mesmas versões, com licença local e caminhos do checkout.
- O shell de automação do Cloud retornou licença inativa (4). O terminal
  gráfico retornou licença ativa (0) e executou o Editor. Usar o contexto
  que passou `unity license status`. Tratar sincronização da licença
  entre contextos e persistência em outra instância como pendências.
- A conta da CLI continua desconectada no terminal gráfico. O KWallet
  respondeu com cofre padrão desbloqueado em outro contexto de diagnóstico,
  mas o terminal gráfico não vê o alias. Um URL HTTPS público da Unity
  abriu pelo mesmo desktop; o lançamento automático do OAuth segue
  pendente. O Hub também fica aguardando o retorno `unityhub://`.
  Nenhuma credencial deve ser incluída no setup, no snapshot ou no Git.
- Em uma máquina com armazenamento seguro disponível, executar
  `unity auth login` e concluir o OAuth no navegador. Conferir `unity auth status`.
  Se usar Unity Personal, estando elegível e de acordo com os termos, Gabriel
  executa `unity license activate --personal --accept-eula`. Com licença
  atribuída, seguir o modo de ativação correspondente. Conferir
  `unity license status` e abrir o Editor apenas com licença ativa. Conta
  de serviço não ativa Personal. O armazenamento da CLI protege a sessão
  da máquina atual. Confirmar estado depois de reabrir na mesma máquina e
  revalidar em instância nova, sem copiar credenciais ou licenças.
  Consultar `unity skill show --path references/auth-license-cloud.md` na versão
  instalada ou o [guia Unity CLI](https://docs.unity.com/en-us/unity-cli/use-unity-cli).

#### Repetir o benchmark somente após mudança relevante

- Criar dois worktrees descartáveis com o mesmo conteúdo de jogo. Usar
  `eff9e7b` para o controle sem pacote e `pilot/unity-pipeline` para o ensaio
  ao vivo. Rodar o script a partir do checkout do piloto. Usar Python já
  disponível (`python` ou `py -3` no Windows), informar os executáveis com
  `--cli` e `--editor`, e manter Library e logs fora do Git.
- Executar `python scripts/pilot/benchmark.py split --project <controle>/game
  --editor <Editor> --logs <logs>`. Repetir em `grouped` no mesmo controle.
  Separar a primeira amostra de preparação/compilação do custo com cache aquecido.
- Executar `python scripts/pilot/benchmark.py stage --project <piloto>/game`
  antes de abrir o projeto. Medir o tempo de
  `unity open <piloto>/game --batchmode --build-target WebGL --until-ready`
  e registrar o PID via `unity status --project-path <piloto>/game`.
  Registrar resolução de pacotes e confirmar Pipeline em loopback. Executar
  `python scripts/pilot/benchmark.py live --project <piloto>/game --logs <logs>`
  e conferir o mesmo PID após as amostras. Incluir o tempo de abertura em
  separado e no total acumulado. Encerrar a instância do piloto ao terminar.
- Comparar as três verificações por amostra, incluindo reabertura da cena,
  hierarquia, transform, ordem do sprite, GUID e Light2D. O runner mede
  tempo, subprocessos medidos, bytes de saída e marcadores de importação
  e recarga do batch nos logs. Registrar recargas/importações do Editor
  ativo com os mesmos marcadores, quando disponíveis. Contar chamadas do
  Codex e medir o texto realmente retornado ao agente à parte. Bytes
  brutos e tempo de shell não medem tokens nem créditos.
- `unity command script eval` agrupa a sonda em uma chamada com resultado
  enxuto. CLI 1.0.1 não tem `unity eval` de nível superior. Manter o runner
  WebGL existente. Considerar adoção com ganho e estabilidade reproduzíveis
  e aprovação de Gabriel.

#### Resultado do benchmark no Cloud

Três rodadas por modo com Unity 6000.7.1f1. Em cada rodada, a mesma sonda
consultou a hierarquia, criou e editou uma cena e a reabriu para validar
transform, ordenação, GUID do sprite e intensidade da Light2D. As nove
rodadas passaram com as mesmas verificações.

| Modo | Mediana por rodada | Inicializações por rodada | Chamadas por rodada | Total de três rodadas |
|---|---:|---:|---:|---:|
| Batchmode separado | 74,263 s | 3 | 3 | 222,559 s |
| Batchmode agrupado | 21,814 s | 1 | 1 | 65,784 s |
| CLI + Pipeline, Editor ativo | 1,677 s | 0 | 1 | 127,068 s, incluindo primeira abertura |

A primeira abertura do Pipeline levou 118,492 s, incluindo preparação do
pacote. As operações foram 5,293 s, 1,606 s e 1,677 s. O PID permaneceu
o mesmo e o servidor escutou apenas em loopback. A sessão encerrou com
sucesso. A reabertura com cache foi medida na validação final abaixo.
A abertura em outra instância Cloud segue pendente. A CLI devolveu 228 bytes por rodada; batchmode
registrou medianas de 32.421 bytes por rodada agrupada e 81.088 por rodada
separada em arquivo. São canais diferentes. Tokens e créditos não estavam
disponíveis.

Os logs registraram 2 importações efetivas nas três rodadas agrupadas,
4 nas três separadas e 112 na inicialização do Pipeline. Foram observados
2 marcadores de reload por rodada agrupada, 6 por rodada separada e 2 na
sessão Pipeline. A sonda não executou build WebGL ou QA visual.

O UPM inicialmente rejeitou o certificado do proxy. A retomada usou
`caFile` com a cadeia de confiança do sistema por `UPM_GLOBAL_CONFIG_FILE`,
restrito ao processo e com TLS validado. Em outros ambientes, usar a
cadeia autorizada local e configurar a CA apenas se necessário.
[Manual de rede do UPM](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-config-network.html)

Usar batchmode agrupado para intervenção curta e manter Editor ativo
para sequências de trabalho quando a licença e o contexto permitirem.
Na validação final, a primeira reabertura com cache levou 29,652 s e
reproduziu a alteração do asset global de URP. O primeiro runner detectou a
mudança e recusou a entrega. A correção `03cc4f6` registrou somente quatro
referências a recursos do depurador do URP, preservando os demais valores.
A reabertura da revisão corrigida levou **17,801 s**, com consulta CLI,
encerramento limpo e nenhum diff em `game/`. A build oficial saiu de uma
árvore limpa e o replay correspondente passou em 960×540 e 640×480.
A revisão independente comparou as 59 capturas com as do diagnóstico.
Persistência da licença em outra instância Cloud e execução real no PC
Windows seguem pendentes. O runner WebGL continua como referência.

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
