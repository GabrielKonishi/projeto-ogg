# Decisões e modificações — Projeto OGG

Regra (Gabriel, 2026-12-23): toda decisão ou modificação relevante entra
aqui, no mesmo commit da mudança — data, o que mudou, por quê, quem
aprovou e arquivos afetados. Decisão substituída não se apaga: marca-se
como substituída, apontando pra nova.

## Registro

- **2026-12-22** — Codinome **Projeto OGG**; Unity/C# + backend ASP.NET
  Core posterior (Godot rejeitado pelo mercado JP/EUA). Aprovado por
  Gabriel. Arquivos: `docs/TOOLS.md`, `AGENTS.md`.
- **2026-12-22** — Conceito: narrativo 2D, cidade pequena com névoa,
  culpa como mecânica sem medidor, matar tentador e sempre
  consequencial, confissão sempre disponível, sem ação/dash.
  Contra-chantagem é defesa e não aumenta culpa. Aprovado por Gabriel.
  Arquivos: `docs/CONCEPT.md`.
- **2026-12-22** — Codex implementa em tarefas pequenas; Gabriel dirige
  e audita (substitui a regra antiga de Gabriel digitar o núcleo).
  Arquivos: `AGENTS.md`.
- **2026-12-22** — V1: arco de 3 dias resolvendo a primeira testemunha
  (apostador), prazo 29/jun à noite → 2/jul às 20h, 8 blocos livres,
  5 lugares; expandir depois pra 4 pessoas / 7 dias. Backend só depois
  do jogo local publicado. Aprovado por Gabriel.
- **2026-12-22** — Abertura "o banco ao lado" na igreja; protagonista
  opção 1 "endividado de casaco"; capa mínima (silhueta na névoa, sem
  joias/tagline). Aprovado por Gabriel. Arquivos: `docs/DIRECAO-VISUAL.md`.
- **2026-12-23** — In-game em inglês (placas, UI, diálogos, prompts);
  documentos de trabalho em pt-BR. Mapa: rua horizontal lateral +
  interiores em cenas fixas; contínua sem corte é evolução pós-v1;
  top-down descartado. Aprovado por Gabriel.
  Arquivos: `docs/MAPA-FUNCIONAL.md`, `docs/DIRECAO-VISUAL.md`.
- **2026-12-23** — Fichas de personagens fechadas como base, incluindo
  vítima Eleanor "Nell" Hart, roubo pro tratamento da irmã (revelado só
  por bilhete da mãe encontrável) e serviço do joalheiro = cobrador de
  "proteção". Mecânica de matar = processo (meio + oportunidade +
  ocultar), nunca prompt "deseja matar?", dicas como pensamento do
  protagonista; level design só com o jogo em andamento.
  Arquivos: `docs/FICHAS-PERSONAGENS.md`.
- **2026-12-23** — **Lista da v1 TRAVADA** por Gabriel: ideia nova só
  entra substituindo algo, nunca somando. Arquivos: `docs/V1-TRAVADA.md`.
- **2026-12-23** — Repo público no GitHub (GabrielKonishi/projeto-ogg);
  toda modificação registrada neste arquivo, no mesmo commit.
  Arquivos: `AGENTS.md` (regra 9), `docs/CODEX-PROMPT.md`.
- **2026-12-23** — Antes de qualquer implementação, Merlin e Codex
  validam se há regras novas (reler AGENTS.md + DECISOES.md); regra nova
  vence hábito antigo, conflito para e pergunta. Aprovado por Gabriel.
  Arquivos: `AGENTS.md` (regra 10), `docs/CODEX-PROMPT.md`.
- **2026-12-23** — Gabriel aprovou M0.1 e o fluxo em etapas para validar
  cedo o jogo no navegador. Base Unity 6000.7.1f1 com URP 2D, igreja
  provisória, build de desenvolvimento e backend apenas documentado.
  Arquivos em `game/`, `backend/README.md`, `.gitignore` e `README.md`.
- **2026-12-23** — Gabriel aprovou a ocultação dentro do quarto bloco e a
  resolução da ação concluída às 20h antes de conferir o prazo. Evita
  cobrar um bloco extra ou perder a última ação. Ver `docs/MAPA-FUNCIONAL.md`.
- **2026-12-23** — Gabriel pediu checkpoints persistentes para retomar sem
  repetir etapas. Fluxo e contexto em `AGENTS.md`, `docs/CODEX-PROMPT.md`,
  `docs/ROADMAP.md` e `docs/CHECKPOINTS.md`.
- **2026-12-23** — Gabriel autorizou M0.2 e a gravação de uma demonstração.
  Para manter a caminhada gratuita e testar a escala, usamos duas vistas
  na mesma cena, câmera fixa na igreja e limitada na rua. E troca de vista
  junto à porta. Fachadas adicionais são apenas cenário. Arte provisória
  original com uma pose parada e 16 de caminhada. Arquivos em
  `game/Assets/ProjectOGG/{Art,Scenes/Boot.unity,Scripts/Exploration.cs}`
  e respectivos metadados, `README.md` e `docs/CHECKPOINTS.md`.
- **2026-12-23** — Gabriel aprovou as regras de controle de tokens.
  O protocolo limita leituras e logs ao necessário, reaproveita builds
  válidos e prioriza testes afetados. O checkpoint registra builds e
  contagens de tokens disponíveis. Arquivos: `AGENTS.md` e
  `docs/CHECKPOINTS.md`.
- **2026-12-23** — Divisão de responsabilidades: Codex monta build +
  regressão; Gabriel passa o zip; Merlin é o publisher no itch.io,
  testa a build publicada e verifica com agentes; melhoria só com
  aprovação do Gabriel. Arquivos: `AGENTS.md` (regra 13).
- **2026-12-23** — Gabriel autorizou M0.3 e as duas correções do aceite
  do M0.2. A conversa gratuita com o apostador usa texto em inglês
  no JSON e uma escolha que muda a fala de retorno durante a sessão.
  A igreja limita a caminhada à área útil. O prompt cabe na câmera e
  o canvas WebGL acompanha o tamanho da janela. Isso mantém o jogador
  visível e a saída legível, com a arte provisória preservada.
  Arquivos: `game/Assets/ProjectOGG/{Scripts,Resources}`,
  `game/Assets/WebGLTemplates/OGG`, `game/ProjectSettings/ProjectSettings.asset`,
  `README.md` e `docs/CHECKPOINTS.md`.
- **2026-12-23** — Gabriel aprovou M0.3.1 antes dos blocos de tempo.
  Cena provisória com apostador sentado em perfil, retratos dos dois e
  diálogo acima dos corpos. Portas, linha do chão e limites foram ajustados
  para legibilidade. E nas portas restantes e no altar exibe um pensamento
  curto. Ao fechar a conversa, o pensamento aponta para a joalheria.
  Gabriel também aprovou validação independente por build (regra 14).
  Arquivos: `AGENTS.md`, `docs/{ROADMAP,CHECKPOINTS}.md`,
  `game/Assets/ProjectOGG/{Art,Resources,Scripts}`.
- **2026-12-23** — Eficiência de tokens aprovada por Gabriel (POC antes do
  push): AGENTS.md enxugado de 1.057 para 328 palavras (-67%), detalhe
  vira ponteiro pros docs; regras 1–14 condensadas sem mudar sentido,
  numeração nova 1–11; validação de regras novas por git diff desde o
  último commit visto; uma sessão por etapa; subagente só com escopo
  fechado e retorno curto. Arquivos: `AGENTS.md`, `docs/DECISOES.md`.
- **2026-12-23** — Gabriel autorizou avançar com o aceite técnico e adiar
  playtests humanos até antes do lançamento monetizado. O aceite humano
  do M0.3.1 fica registrado como pendente. Arquivos: `AGENTS.md` e
  `docs/CHECKPOINTS.md`.
- **2026-12-23** — Gabriel aprovou M0.4. `GameState` serializa o local,
  a flag de conversa e os blocos gastos. R junto ao altar é uma ação
  provisória de 1 bloco na build de desenvolvimento. As interações
  existentes continuam gratuitas. O prazo aparece como pensamento.
  Arquivos: `game/Assets/ProjectOGG/Scripts`, `game/Assets/Editor`
  e `docs/CHECKPOINTS.md`.
- **2026-12-23** — WAIT genérico (R) foi ferramenta de teste do M0.4,
  não mecânica final (Gabriel + game designer sênior): sai da
  experiência do jogador antes/junto do M1, substituído por esperas
  diegéticas (dormir, esperar lugar abrir, vigiar) com objetivo e
  risco. Na v1, nenhuma espera livre sem contexto.
  Arquivos: `docs/DECISOES.md`.
- **2026-12-23** — Gabriel aprovou a prancha do protagonista e do apostador
  como referência de silhueta, figurino e retratos. A adaptação para
  sprites deve preservar essas características e ser conferida na
  escala real do jogo. Arquivo: `concept-art/personagens-protagonista-apostador.png`.
- **2026-12-23** — Mapa de nós/subnós v1 aprovado por Gabriel
  (`docs/MAPA-NOS.md`): espinha+estado, subnós guiando cada rota,
  bilhete da mãe opcional sem destravar rota (só revela destino do
  dinheiro), ausência gradual de personagens por dia.
- **2026-12-23** — Apostador tem esposa e filha adulta (27 anos),
  decisão de Gabriel: nada revelado na v1/demo; no futuro elas
  procuram por ele. Ganancioso, mas tem vida — ausência dele também
  é sentida gradualmente pela família.
- **2026-12-23** — Cidade aprovada por Gabriel: Johnstown,
  Pennsylvania como nome real provisório (fictício ele decide depois).
  Vale estreito/rua única, declínio do aço, igreja católica, bar com
  bookie. Apostador aprovado: deve até 2/jul 21h, impõe 20h por
  margem, viu sair da casa de Nell (blefa que viu tudo), sem polícia
  por dívida ilegal/sem prova. Diálogo curto, banal, sem negociação.
- **2026-12-23** — Nomes aprovados por Gabriel: protagonista
  **Adam Doyle**, apostador **Frank Moretti**.
- **2026-12-23** — Abertura (Gabriel): diálogo Adam/Frank com rosto
  de quem fala; pensamento entre asteriscos; Frank fala e vai
  embora, só então jogador pode se mover. Codex criando concept
  dos personagens.
- **2026-12-23** — Frank aprovado por Gabriel: Esaú moderno, vício,
  falsificou assinatura da esposa (casa garantia) — alavanca da
  contra-chantagem. FUTURO: esposa morre pela dívida não paga,
  Frank vive deprimido, filha (27) cuida dele e da casa
  (floricultura/mercado a decidir). Nada revelado na v1.
- **2026-12-23** — Bookie aprovado por Gabriel: Walter "Mr. Kline",
  agiota com comércios/imóveis (tipo yakuza), SEM sprite, só nome
  citado e medo alheio; sem confronto direto com Adam. Carta à
  família: "You took what was mine, I will take what is yours."
  Conversa capangas no bar ("3 dias, Frank") perdível mas nunca
  indispensável: janelas repetidas + fontes redundantes; perder
  muda culpa, não bloqueia rota. Contra-chantagem 2 camadas:
  Frank entrou na casa de Nell depois e roubou relógio (vira
  suspeito) + assinatura falsificada/casa/credor.
  **SUBSTITUÍDO EM 2026-12-24 (relógio/entrada):** protótipo descartado;
  manter apenas as demais provas já previstas, revisar rota antes de codar.
- **2026-12-23** — Correção de Gabriel: bookie SEM nome real
  revelado (Walter Kline descartado). Chamado de **Boogie**
  (alusão ao homem do saco/bogeyman). Só nome citado, sem sprite.
- **2026-12-23** — Grafia corrigida por Gabriel: **Bogey**
  (paralelo ao Bogeyman de Silent Hill), não Boogie.
- **2026-12-23** — Nó contra detalhado aprovado (ver MAPA-NOS).
- **2026-12-23** — Regra de Gabriel: a cada passo definido,
  consultar agentes; crítico/player é prioridade (público-alvo).
  Respostas em cards, um por agente.
  **SUBSTITUÍDO EM 2026-12-24 (acionamento/formato):** ver revisão de eficiência abaixo.
- **2026-12-23** — Gabriel confirmou para o M1 a escuta opcional
  gratuita e a investigação separada de 1 bloco. Visitas 1 e 3 abrem
  janelas com falas distintas. O rastro no bar confirma as provas
  mesmo após perder a escuta. O slice usa 1 bloco por compromisso
  confirmado, preservando os custos totais do mapa da V1.
- **2026-12-23** — M1 aprovado por Gabriel. Abertura gratuita com
  MAN e retrato do falante, bar provisório, consequências a partir
  de flags e dados de diálogo marcados como placeholder. Estado
  versionado persistido no navegador após mudanças. A ação genérica R
  saiu da experiência. A investigação e a rota avançam os blocos. A
  manhã seguinte na rota de ausência é uma passagem narrativa no
  fim do slice. Arquivos: `game/Assets/ProjectOGG/{Resources,Scripts}`,
  `game/Assets/Editor/GameStateCheck.cs`, `README.md` e `docs/CHECKPOINTS.md`.
- **2026-12-23** — Pós-igreja aprovado: pensamento Adam
  "*I need something strong. I'm not sleeping tonight, even if I
  try.*" Guia ao bar sem marcador; ignorar não pune.
- **2026-12-23** — Gabriel revisou o M1 e confirmou a escuta gratuita
  separada da confirmação paga. A fala nova substitui a indicação
  direta de ir ao bar. Pistas provisórias em dois pontos antecedem a
  confirmação de 1 bloco e os sinais de suspeita. A rota de morte
  passa por meio, oportunidade e ocultação abstratos e espaciais.
  A primeira versão com escolha de rota em menu fica substituída.
  As consequências deixam explícitos o ganho imediato, o risco e a
  cobrança que segue em curso. Save v2 separado do protótipo anterior.
  Arquivos: `game/Assets/ProjectOGG/{Resources,Scripts}`,
  `game/Assets/Editor/GameStateCheck.cs` e `docs/CHECKPOINTS.md`.
- **2026-12-23** — Prioridade gameplay>visual mínimo>história e
  regra PixelLab MCP no AGENTS.md (Gabriel).
- **2026-12-23** — Modelo por tarefa + skill token-saver-codex
  registrados no AGENTS.md (Gabriel).
- **2026-12-23** — Gabriel aprovou os itens 1 e 2 da auditoria. Integrar
  o M1 Cloud e a main preservando o histórico. Separar retomada, histórico
  e trabalho aberto. Versionar build, regressão e capturas. Item 3 e
  instalações novas ficam adiados. Push requer aprovação explícita.
  Arquivos: AGENTS, README, HANDOFF, CHECKPOINTS, BACKLOG, ROADMAP, ASSETS,
  scripts WebGL e WebBuild no Editor.
- **2026-12-23** — Validação do fluxo aprovado nos itens 1 e 2.
  A regressão exige asserções ativas e recusa artefato com hash divergente.
  Mantidas como pendências do backlog a conferência do PC de Gabriel e a
  conta editorial do Merlin. Arquivos: scripts WebGL, README, CHECKPOINTS
  e BACKLOG.

- **2026-12-23** — Gabriel autorizou o merge da branch de integração na main (PR #1, `f7bcef7`) e solicitou otimização estrutural por pesquisa com múltiplos agentes. As regras de modelo do AGENTS (mini/full fixos) foram substituídas por roteamento por tarefa, esforço e disponibilidade (`docs/MODELOS.md`); economia por entrega deve ser medida. Batchmode/replay continua padrão; CLI/Pipeline só piloto incremental autorizado (`docs/UNITY-CLOUD.md`). Não instalar MCPs/skills nem alterar gameplay nesta etapa. Preservadas regras de aprovação, QA, escopo e arte. Arquivos: AGENTS, MODELOS, UNITY-CLOUD, HANDOFF, CHECKPOINTS, DECISOES e README.

- **2026-12-23** — Gabriel aprovou a direção conceitual da igreja e o novo
  posicionamento da abertura: Frank no banco imediatamente atrás de Adam,
  ambos voltados ao altar, coerente com "Não olhe para trás". **Substitui**
  o antigo posicionamento "o banco ao lado" (demais regras preservadas).
  Prancha lateral dessaturada aprovada como referência, não asset de produção.
  Pareceres de arte, narrativa, Unity e crítico/player simulado convergiram;
  refinamentos: fileiras orientadas, piso sem degraus, sprites oficiais e
  legibilidade. Sem ampliar escopo, alterar gameplay ou mudar câmera.
  Próximo: concept do diálogo e validação na escala real. Arquivos:
  `docs/DIRECAO-VISUAL.md`, `concept-art/igreja-paroquial-direcao.png`,
  `docs/ASSETS.md`, `docs/HANDOFF.md`, `docs/CHECKPOINTS.md`.

- **2026-12-24** — Gabriel aprovou práticas de produção inspiradas no vídeo
  Manual de Criação: blockout, cenários modulares em camadas pintadas,
  biblioteca mínima de animação, atmosfera leve, NPC reativo às flags
  existentes e áudio diegético. Revisões de arte, Unity e crítico/player
  simulado favoráveis com critérios de aceite. Aplicação incremental
  nas tarefas já aprovadas, sem novos sistemas/escopo, sem tileset, sem
  medidor de culpa nem instalações; preservar V1, prioridade e QA.
  Arquivos: AGENTS, PIPELINE-PRODUCAO, HANDOFF, CHECKPOINTS.

- **2026-12-24** — Gabriel definiu a chantagem como oportunidade impulsiva,
  não estratégia: Frank conhece Adam de vista, passa casualmente pela casa
  de Nell, vê Adam sair às pressas, segue-o e descobre as joias enterradas,
  deixadas no lugar como indício; depois avista o corpo ensanguentado sem
  ter visto o assassinato. Ninguém mais viu ambos na casa naquela noite.
  Na manhã seguinte observa Adam indo à igreja após noite sem dormir,
  aborda por volta das 05h como Homem Desconhecido sentado atrás dele;
  exige todo o dinheiro da venda. Clara mora separada de Nell e viaja.
  Relógio e roubo por Frank descartados. Revisão de continuidade e player
  favoráveis; data exata (proposta 30/jun 05h, crime 29/jun à noite),
  diálogo literal e adaptação das pistas pendentes de confirmação.
  Oito blocos, prazo 2/jul 20h, lugares e rotas preservados; nenhuma
  mudança de runtime ou escopo. Arquivos: AGENTS, FICHAS-PERSONAGENS,
  MAPA-FUNCIONAL, MAPA-NOS, MAPA-CONSEQUENCIAS, V1-TRAVADA,
  DIRECAO-VISUAL, HANDOFF, CHECKPOINTS.

- **2026-12-24** — Gabriel aprovou a direção criativa de Mercy:
  misericórdia como tema central, sete pecados como eixo de motivação
  sem literalidade obrigatória, Adam ligado ao orgulho, Frank à luxúria
  na busca de prazer pelos jogos. Padre Gustav e dono do bar como
  contrapontos morais. Demais personagens e associações em definição.
  A misericórdia substitui a culpa como tema central, preservando as
  consequências do M1. Arquivos: CONCEPT, FICHAS-PERSONAGENS, HANDOFF.
- **2026-12-24** — Gabriel aprovou câmera 2D lateral, composição
  cinematográfica, cenários em camadas, iluminação, paralaxe,
  microanimações e narrativa ambiental. Visitas à igreja gratuitas,
  reflexões ligadas às pistas e ao discernimento do jogador, bloquinho
  de fatos e confissão distinta. Evitar pistas repetitivas e interfaces
  desnecessárias. Substitui “igreja só pra confessar” e o exemplo
  de entrada paga na igreja. O custo vigente da confissão permanece.
  Arquivos: DIRECAO-VISUAL, PIPELINE-PRODUCAO, MAPA-FUNCIONAL, V1-TRAVADA.
- **2026-12-24** — Consolidação documental e diagnóstico solicitados
  por Gabriel. SLICE-MERCY registra proposta e riscos, sem aprovar
  implementação, ampliar a V1 ou mudar o runtime. ROADMAP, HANDOFF
  e CHECKPOINTS registram a retomada.

- **2026-12-24** — Gabriel aprovou a atualização de Mercy. Os sete
  pecados ficam no fundo narrativo. Pilares mecânicos: culpa,
  discernimento, consequências e transformação progressiva de Adam.
  Culpa, discernimento e dessensibilização são distintos, sem medidores
  visíveis. Alto preserva avaliação e controle. Intermediário reduz
  percepção de risco e alternativas prudentes. Baixo pode retirar
  controle em interações específicas e não é alcançável no arco de
  Frank. Imprudência admite benefícios, informação inútil ou perdas
  coerentes com mundo, contexto e NPC. Progressão completa adiada.
  Arquivos: CONCEPT, HANDOFF, SLICE-MERCY e CHECKPOINTS.
- **2026-12-24** — Gabriel autorizou apenas o blockout lateral da igreja.
  Nave, mobiliário, luz e primeiro plano separados, mais pose provisória
  de Adam na abertura. O enquadramento usa a referência aprovada, com
  Adam e Frank em bancos consecutivos e piso contínuo. Entrada e saída
  gratuitas. Save, evidência e falas mantidos. Arquivos: Exploration,
  Resources/MercyChurch, DIRECAO-VISUAL, ASSETS e CHECKPOINTS.
- **2026-12-24** — Ajustado o espelhamento da pose provisória de Adam
  para que os dois personagens olhem para o altar. Movimento, diálogos
  e câmera mantidos. Arquivo: Resources/MercyChurch/AdamSeated.png.
- **2026-12-24** — Gabriel autorizou revisão de eficiência em branch separada, preservando main e gameplay. Astra/full caro exclusivo mediante autorização por tarefa; Sol Low/Light como padrão localizado, Luna para trabalho mecânico. Substitui o acionamento automático de especialistas e o prompt inicial que exigia leitura integral/recriação de M0.1; manter revisão independente por build com escopo combinado quando possível. Unity: preservar cache, agrupar operações, limitar logs e capturas, reutilizar artefatos compatíveis e validar proporcionalmente. Meta inicial de 30% por entrega aceita, a medir (não comprovada). Sem instalação, alteração de runtime, licença, testes ou escopo; piloto CLI/Pipeline e testes C# puros seguem pendentes de autorização específica. Arquivos: AGENTS, MODELOS, AGENTES em docs, UNITY-CLOUD, CODEX-PROMPT, HANDOFF, CHECKPOINTS, DECISOES.

- **Retomada de eficiência** — Gabriel autorizou integrar `74f4eb2` à main do Cloud
  e validar o PixelLab em modo de consulta. O Editor em batchmode e o runner
  WebGL permanecem em uso. O piloto da Unity CLI com Pipeline segue sujeito
  a autorização e comparação com a execução atual. Geração e substituição
  de assets no piloto visual seguem sujeitas a aprovação.

- **Piloto Unity CLI/Pipeline** — Gabriel autorizou o piloto isolado para
  comunicações com o Editor ativo e comparação com batchmode. Runner
  WebGL e regressões seguem como referência. Integração da dependência
  à main aguarda resultado e aprovação.

- **Retorno do Unity Hub no Cloud** — Gabriel autorizou solicitar uma
  exceção específica para `unityhub://` na política gerenciada do navegador.
  Manter as demais regras. A solicitação depende de um canal administrativo.

- **Retomada híbrida do piloto** — Gabriel autorizou a preparação de Cloud
  e Windows com as mesmas versões, checkpoints e sonda transferíveis por Git.
  Unity CLI/Pipeline para operações no Editor ativo quando houver ganho.
  Dependência experimental isolada e runner WebGL preservado.

- **Cofre do Unity no Cloud** — Gabriel autorizou preparar o cofre do
  sistema já disponível. A configuração de criptografia e a senha ficam
  com o usuário, na janela nativa do KWallet.

- **Cofre padrão do Cloud** — Gabriel concluiu a criação pelo KWallet.
  OAuth oficial e ativação seguem separados; armazenamento inseguro não foi
  habilitado.

- **Contexto licenciado do piloto** — O terminal gráfico do Cloud é o
  contexto validado para iniciar o Editor nesta instância. Conferir licença
  separadamente em cada contexto e usar um sprite já importado na sonda,
  preservando assets e metadados do jogo.

- **Resultado do piloto Unity CLI/Pipeline** — A comparação mostrou ganho
  com o Editor já aberto e custo adicional na primeira preparação.
  Recomendar CLI para iterações repetidas, batch agrupado para operações
  isoladas e runner atual para WebGL. Pacote e lock ficam na branch piloto
  até verificação da alteração espontânea de URP e aprovação.

- **Compatibilidade URP no piloto** — Registrar apenas as referências do
  depurador de renderização que o Unity passou a serializar após resolver
  o Pipeline. Os recursos pertencem ao URP instalado. Preservar os 21 IDs
  da lista de runtime, os valores de renderização, cenas e metadados.
  Aceitar a integração somente após build oficial com árvore limpa.

- **Adoção Unity CLI/Pipeline** — Atendidas as condições de Gabriel:
  reabertura e conexão aprovadas, runner original produziu ZIP limpo e
  replay das duas rotas passou com revisão independente. Adotar CLI no
  Editor ativo para iterações, batch agrupado para operações isoladas,
  C# direto para programação e runner original para WebGL. Medir consumo
  nas próximas três implementações comparáveis.
