# Retomada do Projeto OGG

## M0.1 · 2026-12-23
- **Objetivo** — Validar a base Unity 2D URP no navegador.
- **Progresso** — M0.1 concluído na nuvem. Cena estática, ainda sem controles.
- **Alterações** — Projeto em `game/`, intenção em `backend/`, regras e fluxo nos documentos.
- **Validações** — Unity 6000.7.1f1, importação com código 0, Boot habilitada e URP 17.7.0 ligado ao Renderer2D. Build WebGL Development com código 0. Chromium 960×600 sem erros. RGB da janela (255,205,131), moldura (37,51,63) e banco (16,25,33).
- **Pendências** — Áudio e PC local sem teste. O gerenciador de pacotes relatou erros de certificado na importação, mas resolveu as dependências.
- **Próxima ação** — M0.2 após revisão de Gabriel. Planejar movimento, câmera e passagem entre igreja e rua. Caminhar não gasta blocos.

## M0.2 · 2026-12-23
- **Objetivo** — Caminhar entre igreja e rua sem gastar blocos.
- **Progresso** — Concluído na nuvem. Vídeo MP4 de 34,7 s entregue fora do Git.
- **Alterações** — Boot, Exploration, cenários e sprites de caminhada.
- **Validações** — Importação com código 0, referências do cenário e 17 poses conferidas. WebGL com código 0. Chromium 960×600 sem erros, E distante ignorado, E mantido com uma saída, caminhada até HOME e retorno à igreja. MP4 H.264 decodificado e conferido.
- **Pendências** — Arte provisória, demais fachadas sem interação. Outras resoluções e áudio sem teste.
- **Próxima ação** — Após revisão de Gabriel, M0.3 com interações e diálogo condicional.

## Controle de tokens · 2026-12-23
- **Objetivo** — Aplicar o protocolo aprovado e sincronizar o projeto com o GitHub.
- **Progresso** — Regras incorporadas ao protocolo do repositório.
- **Alterações** — `AGENTS.md`, `docs/DECISOES.md` e este checkpoint.
- **Validações** — Diff revisado. Zero builds, pois os arquivos do jogo
  permanecem iguais ao M0.2 validado. Contagem de tokens por etapa indisponível.
- **Pendências** — Nenhuma. Push conferido em origin/main (1b796bf).
- **Próxima ação** — Retomar M0.3 pelo checkpoint do M0.2.

## M0.3 · 2026-12-23
- **Objetivo** — Validar interação e diálogo condicional e corrigir os dois bugs da igreja.
- **Progresso** — M0.3 concluído após incorporar a regra 13. ZIP WebGL validado com `index.html` na raiz.
- **Alterações** — Diálogo JSON com o apostador, limites da caminhada, prompt e canvas responsivos.
- **Validações** — Regra 10 conferida. Uma build WebGL de desenvolvimento (código 0) para as mudanças de jogo. Regressão no ZIP extraído:
  - `PASS 960x540 … Errors=0` e `PASS 640x480 … Errors=0`.
  - Em ambos, prompt de saída inteiro, personagem visível nos dois limites, ida até HOME e retorno à igreja. Eventos observados: `Opening → Closed → Opening → Answer → Closed → Street → Church → Reminder`. Movimento bloqueado no diálogo e E mantido provocou uma única saída.
  - Arte do M0.2 preservada. Contagem de tokens por etapa indisponível.
- **Pendências** — Gabriel repassa o ZIP e Merlin testa a build publicada. Arte e silhueta ficam para o polimento.
- **Próxima ação** — Etapa seguinte aprovada no checkpoint M0.3.1 abaixo.

## M0.3.1 · 2026-12-23
- **Objetivo** — Validar a cena provisória aprovada por Gabriel antes do M0.4.
- **Progresso** — Build de desenvolvimento concluída e ZIP íntegro, com index.html na raiz. MP4 da execução real com 21 s, entregue separadamente.
- **Alterações** — Apostador sentado e retratos PROVISIONAL, portas e planos, chão e limites, pensamento de interação e indicação da joalheria. Regra 14 e roadmap atualizados.
- **Validações** — Regra 10 conferida. Uma build WebGL com sucesso. Regressão do ZIP extraído em Chromium: PASS 960×540 e 640×480, zero erros. Cobriu movimento, câmera, clamps, altar, E mantido, diálogo condicional e ida e volta. Revisão técnica do ZIP sem bloqueios. QA independente em 640×480 confirmou quatro fachadas distintas com E e zero erros. A revisão de primeira impressão no vídeo identificou o apostador, 2 de julho às 20h e a joalheria. Em certas posições o jogador pode cruzar a silhueta do apostador, com os dois fora da caixa de diálogo. Contagem de tokens indisponível.
- **Pendências** — Aceite humano de 30 s adiado até antes do lançamento monetizado por Gabriel. Validação publicada pelo Merlin permanece pendente e o M0.4 foi autorizado.
- **Próxima ação** — Retomar M0.4 com o aceite técnico. Gabriel repassa o ZIP para Merlin.

## M0.4 · 2026-12-23
- **Objetivo** — Validar estado único e oito blocos com custo por ação.
- **Progresso** — Concluído tecnicamente. ZIP WebGL íntegro com `index.html` na raiz e MP4 de 29 s separado.
- **Alterações** — GameState serializável, custo em prompt e ação provisória R no altar. Abertura, conversa, portas e caminhada ficam gratuitas.
- **Validações** — Uma build WebGL com sucesso. Editor passou JSON, gasto exato, limite e retenção das flags. QA independente em 960×540 e 640×480 passou com zero erros: R mantido gastou um bloco, gastos de 7 a 0 após a ida e volta e nono R bloqueado. Caminhada, porta, altar e diálogo continuam gratuitos. A fala Reminder persistiu. Teste extra até a joalheria confirmou caminhada, câmera, E gratuito e retorno. Revisão Unity e UX sem bloqueios. Tokens por etapa indisponíveis.
- **Pendências** — Playtest humano antes do lançamento monetizado e aceite publicado pelo Merlin. Estado serializável nesta etapa, sem save entre sessões.
- **Próxima ação** — Gabriel repassa o ZIP para Merlin. Retomar pelo M1 conforme o roadmap.

## Referência visual dos personagens · 2026-12-23
- **Objetivo** — Fixar a referência visual dos dois personagens.
- **Progresso** — Prancha aprovada por Gabriel.
- **Alterações** — Imagem em `concept-art/personagens-protagonista-apostador.png`.
- **Validações** — Aprovação visual da prancha. Zero builds, pois os assets do Unity não mudaram.
- **Pendências** — Validar leitura das silhuetas e retratos na escala do jogo quando forem adaptados.
- **Próxima ação** — Retomar M1 pelo checkpoint M0.4. Usar a prancha ao preparar os sprites.

## M1 · 2026-12-23
- **Objetivo** — Comparar ganho e pressão após as duas rotas no bar.
- **Progresso** — Pull concluído em 7a93e10 e escolha de custo aprovada por Gabriel. Uma build WebGL concluída, ZIP com index.html na raiz e MP4 separado de 55 s.
- **Alterações** — Abertura, bar, dados placeholder, janelas opcionais, flags, rotas e save versionado.
- **Validações** — Estado, custo, flags e JSON passaram no editor. QA independente no Chromium: PASS contra-chantagem em 960×540 e ausência em 640×480, sem erros. Escuta manteve 8, investigação 8→7, decisão 7→6. Segunda visita sem escuta, terceira com variante. Outra rota completada sem ouvir. Recarga preservou rota e conhecimento. Cancelar, sair, retornar e reler a consequência foram gratuitos. Unity revisou persistência e atomicidade. Crítico confirmou a diferença visual das rotas e apontou texto pequeno e identificação fraca do narrador em 640 px. Contagem de tokens indisponível.
- **Pendências** — Aceite humano (2 de 3 em 30 s) e teste publicado pelo Merlin. Melhorar a leitura em 640 px ao revisar os placeholders.
- **Próxima ação** — Gabriel repassa o ZIP ao Merlin. Retomar com o resultado do slice e as prioridades do próximo marco.

## M1 revisado · 2026-12-23
- **Objetivo** — Aplicar a revisão de Gabriel às pistas, ao compromisso e às consequências.
- **Progresso** — Pull em d6c37e0. ZIP WebGL aprovado tecnicamente com index.html na raiz e MP4 da execução real com 68 s.
- **Alterações** — Pensamento aprovado uma vez ao sair da igreja, duas pistas independentes, confirmação de custo, suspeita visível, três batidas espaciais e save v2.
- **Validações** — Duas builds WebGL. A segunda corrigiu o reaparecimento na rua ao recarregar, encontrado na revisão Unity. Editor confirmou pistas separadas, JSON, cobrança, abordagem e limite. QA no ZIP final: PASS contra-chantagem em 960×540 e morte em 640×480 sem escuta, zero erros. Confirmou pensamento uma vez, custos 8→7→6, cancelamento e reaparecimento na entrada do bar. Crítico confirmou a leitura do custo e apontou ambiguidade sobre quem hipotecou a casa, além de a sala vazia enfraquecer os olhares descritos. Tokens por etapa indisponíveis.
- **Pendências** — Aceite do Merlin na publicação e teste humano 2 de 3 em 30 s. Rever atribuição das falas e figurantes quando os placeholders forem substituídos.
- **Próxima ação** — Gabriel repassa o ZIP final ao Merlin.

## Integração e automação · 2026-12-23
- **Objetivo** — Preservar o M1, reconciliar regras e validar a automação aprovada.
- **Progresso** — Merge 3b727ac une 3cf2fb3 e f051ba6. M1 preservado em referência local e cópias de ZIP, MP4 e relatório com SHA-256.
- **Alterações** — HANDOFF, backlog, roadmap, inventário inicial de assets e scripts WebGL.
- **Validações** — Históricos local e remoto verificados. Código de gameplay, assets e metadados idênticos ao M1 Cloud. QA do ZIP preservado passou em 960×540 e 640×480 com capturas. Uma build de validação no Unity 6000.7.1f1 usando o runner novo, teste de estado PASS e ZIP novo aprovado em replay focal em 640×480. Hash incorreto, diretório existente e execução direta com asserções desativadas foram rejeitados. QA independente identificou e foi corrigido o risco do ambiente PYTHONOPTIMIZE. Contagem de tokens indisponível.
- **Pendências** — Push da branch aguarda aprovação do Gabriel. Aceite humano e versão publicada do M1 seguem pendentes.
- **Próxima ação** — Após aprovação, enviar apenas a branch de integração para revisão no GitHub.

## Merge e política de eficiência · 2026-12-23
- **Objetivo** — Integrar M1 validado e registrar roteamento de modelos/automação Unity.
- **Progresso** — PR #1 merged na main (`f7bcef7`); 10 commits de integração preservados. Três agentes pesquisaram modelos, Unity e fluxo; fontes oficiais e benchmarks verificados, vídeos recentes avaliados por descrições/capítulos (não reprodução integral).
- **Alterações** — AGENTS, MODELOS, UNITY-CLOUD, HANDOFF, decisões, README; sem modificações de gameplay ou dependências.
- **Validações** — GitHub confirmou merge e zero diferenças de arquivos entre branch integrada e main imediatamente após merge. Documentação revisada contra runner existente; zero builds por alteração documental. Nenhuma economia medida.
- **Pendências** — Licença/cold-start Cloud, testes C# fora do Editor, piloto CLI/Pipeline, PixelLab, aceite humano e itch.io continuam pendentes.
- **Próxima ação** — Sincronizar Cloud sem perder mudanças locais, retomar a próxima etapa aprovada pelo HANDOFF; aplicar roteamento e registrar métricas reais.

## Direção visual da igreja · 2026-12-23
- **Objetivo** — Fixar a atmosfera da igreja e a encenação da abertura sem ampliar a V1.
- **Progresso** — Gabriel aprovou a referência e Frank no banco atrás de Adam; pareceres de arte, narrativa, Unity e player/crítico simulado favoráveis.
- **Alterações** — Prancha `concept-art/igreja-paroquial-direcao.png`, DIRECAO-VISUAL, DECISOES, ASSETS e HANDOFF; nenhuma alteração no runtime.
- **Validações** — Consistência documental com câmera fixa, escala única, escopo travado e prioridade do M1; zero builds (conceito/documentação). Revisão de player foi simulada, não playtest.
- **Pendências** — Corrigir fileiras/retirar degraus, preservar sprites oficiais, validar a cena em 960×540 e 640×480 e leitura sem contexto. Termos/crédito da referência a conferir antes de reutilização como asset final.
- **Próxima ação** — Gerar concept específica do diálogo quando autorizado; manter roteiro e roadmap vigentes.

## Práticas de produção · 2026-12-24
- **Objetivo** — Incorporar técnicas úteis do vídeo ao fluxo do OGG sem ampliar a V1.
- **Progresso** — Gabriel aprovou; arte, Unity e crítico/player simulado revisaram limites e aceite.
- **Alterações** — AGENTS, PIPELINE-PRODUCAO, DECISOES, HANDOFF; nenhum runtime, dependência ou asset alterado.
- **Validações** — Consistência com escopo, câmera, flags, prioridade, PixelLab sob autorização e runner. Zero builds (documentação); nenhuma alegação de teste no Unity.
- **Pendências** — Aplicar por etapa autorizada, conferir licenças e validar na build/aceite humano.
- **Próxima ação** — Retomar M1/M2 conforme HANDOFF; usar pipeline quando trabalhar nas cenas/arte/áudio já previstos.

## Continuidade da abertura · 2026-12-24
- **Objetivo** — Fixar a motivação oportunista de Frank e retirar o relógio do protótipo.
- **Progresso** — Gabriel aprovou a sequência narrativa e a exigência integral do dinheiro; abertura por volta das 05h, identidade inicialmente desconhecida.
- **Alterações** — AGENTS, fichas, mapas, V1-TRAVADA, DIRECAO-VISUAL, DECISOES, HANDOFF; sem mudança de runtime.
- **Validações** — Revisão narrativa e player/crítico simulada; prazo e 8 blocos mantidos; zero builds por alteração documental.
- **Pendências** — Data exata, texto literal do diálogo, apresentação da recuperação das joias e revisão da contra-chantagem sem relógio, antes de implementar.
- **Próxima ação** — Fechar calendário e roteiro com Gabriel, depois atualizar apenas tarefas aprovadas.

## Consolidação documental de Mercy · 2026-12-24
- **Objetivo** — Registrar a direção aprovada, diagnosticar a base técnica e propor um slice reduzido.
- **Base** — `48dc29b`, atualizado por fast-forward. M1 revisado `3cf2fb3` permanece a referência jogável.
- **Progresso** — Decisões consolidadas. Diagnóstico, divergências, recorte e critérios propostos em `SLICE-MERCY.md`.
- **Alterações** — Somente documentação de conceito, fichas, direção visual, pipeline, mapa, V1, roadmap, handoff e registros.
- **Validações** — Diff e links documentais conferidos. Código, assets, `.meta` e scripts idênticos à base. Zero builds. Sem troca de modelo ou ativação de Fast nesta execução. Créditos indisponíveis.
- **Pendências** — Aprovação do recorte, pista que substitui o relógio, detalhes de reflexão/bloquinho/confissão, data e diálogo da abertura, e aceites humano e publicado do M1.
- **Próxima ação** — Revisar a proposta de blockout lateral da igreja para aprovação de Gabriel.

## Blockout Mercy — igreja · 2026-12-24
- **Objetivo** — Consolidar pilares e validar a igreja em duas resoluções.
- **Progresso** — Partida de 96d7ec4. Blockout em camadas validado tecnicamente na build de 49c1fbb.
- **Alterações** — PNGs provisórios e ordenação visual. Nenhuma mudança em save, pistas, diálogos ou progressão psicológica.
- **Validações** — Duas builds via runner. A segunda corrigiu a orientação da pose sentada. SHA-256 do ZIP final: ea603d66432e0e255e9752d1d239c66ae648ad1ffcd897409df766c323c09394. Editor passou o teste de estado do M1. QA independente no Chromium passou em 960×540 e 640×480: abertura, movimento bloqueado, clamps, E mantido, retorno, pensamento único e saldo 8/8, sem erros. Revisão Unity verificou ordem/visibilidade das camadas. Crítico confirmou composição e legibilidade e apontou contraste baixo do casaco sentado em 640 px e diferença de cor ao levantar. Arte/falas/save do M1 preservados; o replay do bar completo não foi repetido. Créditos indisponíveis.
- **Pendências** — Avaliação visual do Gabriel. Capturas e regressão no Cloud sob `/workspace/scratch/mercy-church`. Contraste e continuidade da pose ficam para a próxima revisão visual.
- **Próxima ação** — Revisar capturas e definir o próximo recorte autorizado. Pista substituta, calendário, falas e progressão permanecem pendentes.
## Revisão de eficiência · 2026-12-24
- **Objetivo** — Reduzir consumo por entrega sem reduzir qualidade.
- **Progresso/alterações** — Política de modelos, revisão seletiva, retomada e operação Unity consolidadas em documentação. Prompt antigo substituído; histórico preservado.
- **Validações** — Revisão documental; não se aplica build. Nenhuma alteração de runtime, dependências, assets ou runner. Economia ainda não medida.
- **Pendências** — Integração aprovada separadamente; selecionar perfil real no Cloud, medir próximas três tarefas; CLI/Pipeline e testes C# puros pendentes.
- **Próxima ação** — Sincronizar após integração, preservar trabalho local e retomar HANDOFF.

## Integração de eficiência e retomada PixelLab
- **Objetivo** — Integrar `74f4eb2` à main e concluir a verificação interrompida do PixelLab.
- **Progresso** — Partida limpa em `92066e9`, preservada na branch `backup/mercy-92066e9`. Merge local `1238256`. O ponto interrompido era a autenticação após configurar o MCP, à espera do segredo.
- **Alterações** — Conflitos conciliados em DECISOES, CHECKPOINTS e HANDOFF, preservando os dois históricos. Análise da Unity conforme UNITY-CLOUD. Código, assets e runner preservados.
- **Validações** — Diff e igualdade de `game`, `scripts` e `concept-art` com a base. SHA-256 do ZIP da igreja conferido com o registro anterior. PixelLab listou e respondeu `get_balance` e `search_help` no servidor oficial via HTTPS. Zero builds, gerações, créditos PixelLab consumidos ou agentes adicionais. Sem telemetria de consumo Codex nesta execução.
- **Pendências** — Push, persistência do MCP em instância nova, aceite visual e aprovação de qualquer geração ou instalação. Redução de 30% por entrega ainda a medir.
- **Próxima ação** — Revisar as capturas da igreja e definir o piloto de consistência das poses de Adam; usar o ZIP já validado como referência.

## Piloto Unity CLI/Pipeline
- **Objetivo** — Medir a eficiência de consultas e edições equivalentes no Editor ativo e em batchmode.
- **Progresso** — Worktree `/workspace/ogg-pipeline-pilot`, branch `pilot/unity-pipeline`, base `eff9e7b`. Cache copiado do checkout principal. Sonda de cena descartável e runner de medição preparados em `/workspace/scratch/ogg-pipeline`.
- **Alterações** — `com.unity.pipeline` 1.2.0 fixado no manifesto via CLI oficial 1.0.1, só na branch. Lock sem resolução. Main, runner, assets, GUIDs e gameplay preservados.
- **Validações** — Registro oficial acessível. Batch inicial encerrou com código 198, licença inválida/indisponível, em 4,154 s. CLI status retornou 12, sem Editor. Nenhuma operação de cena concluída, nenhuma build ou recompilação medida. Hash do ZIP Mercy revalidado. Sem métricas Codex de tokens ou créditos.
- **Pendências** — Reativação da licença, comparação batch agrupado e fracionado vs. Pipeline quente, estabilidade e eventual aceitação. Meta de 30% sem medição.
- **Próxima ação** — Com licença ativa, rodar o controle no worktree com o manifesto de base; depois reaplicar o pin já validado e medir CLI até a verificação da cena reaberta. Seguir UNITY-CLOUD.

## Retorno do Unity Hub bloqueado no Cloud
- **Objetivo** — Concluir o login do Hub e liberar a validação da licença.
- **Progresso** — Hub e segundo perfil Chromium reabertos após resolver bloqueios antigos. O HTTPS do login chegou ao retorno `unityhub://`; o Hub permaneceu em Signing in.
- **Alterações** — Retomada documentada. Política do navegador e instalações intactas.
- **Validações** — Handler Linux registrado para o Hub, política visível aos dois Chromium bloqueia por padrão e não inclui `unityhub://`. Cloud com rede irrestrita. Sem teste bem-sucedido de licença ou build.
- **Pendências** — Alteração da política por administrador. A sessão não oferece canal para enviar a solicitação ou aplicar esse tipo de exceção.
- **Próxima ação** — Solicitar a exceção do protocolo, iniciar login novo após a aprovação e validar a licença pelo Editor no worktree do piloto.

## Retomada híbrida e diagnóstico da licença
- **Objetivo** — Retomar o piloto sem reabrir o Editor antes de habilitar a licença e preparar sua execução em outro ambiente.
- **Progresso** — Confirmada a integração local de `74f4eb2` na main `eff9e7b`; piloto retomado de `ae8f61a`, sucessor de `4a55dbf`. CLI 1.0.1, Editor 6000.7.1f1 e WebGL presentes. Pipeline 1.2.0 somente declarado na branch.
- **Alterações** — Sonda existente versionada e runner Python portátil para os três modos. Documentado OAuth e ativação pelo fluxo oficial. Sem instalação, build ou alteração de runtime.
- **Validações** — `license status` inativo (4). `auth status` falhou por acesso ao perfil na sandbox e, com acesso normal, retornou desconectado (3). `doctor` reportou falha no armazenamento seguro; o barramento gráfico consultado não ofereceu Secret Service. Teste simulado do runner passou nos três modos, bloqueio sem licença e propagação de erro. C# e Pipeline ao vivo ainda sem teste.
- **Pendências** — Login, ativação, persistência real, resolução do lock e benchmark em Editor licenciado. Tokens, créditos e redução de 30% sem medição. Push e merge pendentes.
- **Próxima ação** — Ativar uma licença pelo fluxo oficial no Windows ou disponibilizar armazenamento seguro no Cloud para login. Iniciar a medição isolada após confirmar licença ativa.

## Cofre de credenciais no Cloud
- **Objetivo** — Habilitar armazenamento seguro para o login da Unity CLI.
- **Progresso** — KWallet existente ativado no barramento gráfico; Secret Service passou a responder. Assistente para criar o cofre Unity Cloud aberto.
- **Alterações** — Serviço iniciado sem instalação de pacotes, senha ou ajustes de política.
- **Validações** — Alias padrão ainda ausente e diagnóstico da Unity incompleto. Confirmada a janela nativa com escolha de criptografia.
- **Pendências** — Gabriel escolhe a criptografia e cria o cofre. Login, licença e persistência seguem sem validação.
- **Próxima ação** — Confirmar alias padrão e `credential-store` no mesmo barramento; depois iniciar o OAuth oficial e validar a licença antes de retomar o piloto.

## Cofre criado e tentativa de OAuth
- **Objetivo** — Validar o cofre criado e iniciar a autenticação oficial.
- **Progresso** — Secret Service respondeu com cofre padrão configurado e desbloqueado. CLI desconectada; diagnóstico ainda não reconheceu o armazenamento.
- **Alterações** — Tentativa de login da CLI no desktop; nenhuma instalação, ajuste de política ou abertura do Editor.
- **Validações** — O processo iniciou o OAuth da Unity por HTTPS, mas o abridor do desktop não mostrou a página de autenticação. Licença e benchmark seguem sem validação.
- **Pendências** — Confirmar integração CLI/cofre e resolver abertura do OAuth no desktop.
- **Próxima ação** — Diagnosticar o abridor do navegador no contexto da sessão gráfica e revalidar a licença antes de abrir o Editor.

## Diagnóstico por sessão e primeira execução real
- **Objetivo** — Distinguir o bloqueio de login da licença efetivamente usada pelo Editor.
- **Progresso** — Shell de automação retorna `LICENSE_NOT_ACTIVE` (4). Terminal gráfico retorna licença ativa (0), mesmo com `auth status` desconectado. O cofre padrão não aparece nessa sessão; outro barramento mostrou o cofre desbloqueado.
- **Alterações** — Corrigida apenas a sonda: o primeiro teste chegou ao método C# e falhou porque o PNG do blockout é importado como textura. A sonda agora referencia um sprite já importado e identifica falhas de hierarquia e sprite separadamente.
- **Validações** — Batch agrupado no worktree descartável a partir de `eff9e7b`: saída 0, seed/edit/verify passaram, 25,868 s e uma inicialização medida. Cena reaberta com hierarquia, referência, transform, ordenação e Light2D corretos. Site público da Unity abriu pelo desktop; abertura automática do OAuth continua sem confirmação. Nenhuma build WebGL. Código do jogo, assets e runner preservados.
- **Pendências** — Medir as amostras comparáveis, batch dividido e Pipeline ativo. Estabilidade da licença entre contextos e persistência em instância nova são desconhecidas. Economia de tokens não medida.
- **Próxima ação** — Retomar as medições no terminal gráfico após `unity license status`, usando a sonda corrigida. Não repetir login para obter a licença enquanto esse contexto seguir ativo.

## Benchmark Unity CLI/Pipeline concluído
- **Objetivo** — Comparar as mesmas operações de cena em três modos no Cloud licenciado.
- **Progresso** — Três amostras por modo com saídas equivalentes. Medianas 74,263 s separado, 21,814 s agrupado e 1,677 s no Editor ativo. Primeira abertura Pipeline 118,492 s. Três rodadas incluindo a abertura do Pipeline somaram 127,068 s; agrupado somou 65,784 s.
- **Alterações** — Pipeline 1.2.0 resolvido no lock da branch. UPM usou cadeia de confiança do sistema em configuração temporária do processo. Arquivados fora do Git o diff automático de URP e os arquivos de teste; asset original e runner preservados.
- **Validações** — Mesma hierarquia, posição, sprite e Light2D após reabrir. Mesmo PID nas três amostras CLI, servidor apenas em loopback e encerramento limpo. Ganho de tempo de 92,31% com Editor ativo comparado ao batch agrupado, excluindo a primeira abertura. Sem build WebGL ou medição de tokens.
- **Pendências** — Reabertura com cache, impacto da alteração automática em URP, regressão WebGL e aprovação de adoção. Licença testada no terminal gráfico, não em instância nova.
- **Próxima ação** — Avaliar adoção em sequências de edição antes de integrar à main. Resultados brutos no Cloud em `/workspace/scratch/ogg-pipeline/benchmark-summary.json`.

## Reabertura e correção de compatibilidade URP
- **Objetivo** — Verificar reabertura com cache e estabilidade do runner original antes da main.
- **Progresso** — Branch experimental publicada com `a80d17c`. Reabertura em 29,652 s, comparada a 118,492 s com preparação inicial. CLI leu os cinco objetos raiz e o GUID do sprite com o mesmo PID antes/depois.
- **Validações** — O primeiro runner recusou o ZIP por detectar alterações no projeto, embora o Editor tenha emitido o player. A alteração da build foi limitada a quatro referências do depurador; seus GUIDs resolvem no pacote URP oficial. Revisão independente conferiu o diff. O diff de reabertura, que também esvazia a lista gerada de IDs em modo Editor, ficou fora do commit.
- **Alterações** — Normalizadas na branch piloto apenas as cinco linhas geradas para os recursos do depurador, com os IDs e valores anteriores preservados.
- **Pendências** — Build oficial limpa da correção e replay completo do ZIP; estabilidade da árvore na reabertura com a correção. Main preservada.
- **Próxima ação** — Reutilizar cache e rodar o mesmo runner na revisão da correção.

## Validação final e adoção do Pipeline
- **Objetivo** — Publicar e validar a revisão candidata à main, preservando o jogo e o runner.
- **Progresso** — Branch `pilot/unity-pipeline` publicada com `a80d17c`. Em `03cc4f6`, pacote com cache abriu em 17,801 s, aceitou a consulta à cena e fechou com árvore de jogo limpa.
- **Alterações** — Quatro referências ao depurador do URP e dependência Pipeline 1.2.0. Código C#, gameplay, cenas, GUIDs, `.meta`, ProjectSettings e runner WebGL iguais à base `eff9e7b`. Diretrizes híbridas consolidadas.
- **Validações** — Build oficial e replay exit 0, ZIP SHA-256 `9aa1fae91b148d9ef69381ec90b9b35196d2b7a88d238d4458135bd5133530cd`. Contra-chantagem em 960×540, morte em 640×480, recarga e consequências sem erros. Revisão independente aprovou; 46 de 59 capturas idênticas ao diagnóstico e 13 com variação na região do personagem. Boot, prazo e entrada do bar idênticos nas duas larguras. ZIP e registros Cloud em `/workspace/scratch/ogg-pipeline/final-validation`.
- **Pendências** — Persistência da licença em nova instância, reprodução no Windows, playtest humano e métricas de tokens. Nenhum benchmark repetido nesta rodada.
- **Próxima ação** — Retomar a revisão visual do contraste e das três poses de Adam; geração ou troca de assets aguarda aprovação. Medir três implementações comparáveis conforme MODELOS.
