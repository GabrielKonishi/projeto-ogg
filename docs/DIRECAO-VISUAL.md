# Direção visual — Projeto OGG (escolhas registradas, não renegociar sem Gabriel)

## Tom
- Cru e brutal, nada heroico, nada anime, nada bonito. Culpa contida, sem melodrama.
- Protagonista acabado, comum, não bonito: alto, magro, curvado, casaco longo gasto.
- Ninguém é vilão caricato: rostos neutros/cansados, ameaça falada baixo e banal.
- Igreja fria, vazia e comum (não gótica). Cidade pequena com névoa.

## Direção cinematográfica aprovada — Mercy
- Câmera 2D lateral. Composição, cenários em camadas, iluminação, paralaxe,
  microanimações e narrativa ambiental orientam a apresentação.
- Preservar a leitura lateral e os enquadramentos fixos dos interiores.
  A profundidade vem da organização dos planos e da iluminação.
  Testar a paralaxe onde já há deslocamento lateral de câmera.
- A imagem deve ajudar a ler o espaço e o estado da cena. Evitar que
  efeitos escondam pistas, prompts ou contrastes de personagens.
  Reaproveitar a escala e a paleta aprovadas.

## Formato de tela (o jogo real)
- SEM cutscenes. Tudo no gráfico do jogo, câmera lateral fixa, sprites simples.
- Diálogo estilo RPG clássico: rosto (retrato neutro) + texto em caixa compacta abaixo.
- UI: data/período estilo Persona desgastado ("JUN 29 — NIGHT"), blocos de tempo
  cinza/preto no topo (NUNCA bloco vermelho = leria como medidor de culpa).
- Prazo como pensamento/consciência, não HUD gritante.
- Entrada da igreja: "E — Enter · FREE". Quando houver ação com
  custo, indicar o bloco na própria ação antes de confirmar.

## Escala/dimensão (régua única)
- Personagem ~30% da altura da tela, MESMA altura nas três cenas (igreja/rua/joalheria).
- Na rua: 1/3–1/4 da fachada térrea, claramente menor que a porta, pés perto das vitrines.
- Caixa de diálogo compacta, sem cobrir os corpos; retrato legível.

## Igreja — direção conceitual aprovada (2026-12-23)
- Referência aprovada por Gabriel: [prancha da igreja](../concept-art/igreja-paroquial-direcao.png).
  Três recortes da mesma igreja, não três cenas nem uma visão panorâmica.
- Igreja paroquial católica pequena e cotidiana; nave retangular, paredes claras
  envelhecidas, bancos de madeira, janelas discretas, altar e ambão simples.
  Paleta cinza-marrom dessaturada, luz natural contida, silêncio e intimidade.
- Câmera lateral fixa conforme o formato da v1; profundidade discreta, sem
  panorâmica, zoom, plataformas ou degraus; piso contínuo. Usar o painel central
  como base do diálogo. Não copiar literalmente os personagens da prancha:
  preservar os sprites/silhuetas oficiais e escala de ~30% da tela.
- Refinar os bancos em fileiras voltadas ao altar; uma cruz no altar, sem
  reproduzir cruzes decorativas extras da prancha. A referência não é asset final.

## Encenação aprovada — abertura "não olhe para trás"
- Substitui o posicionamento anterior ("o banco ao lado"): Adam sentado de
  perfil voltado ao altar; Frank senta no banco imediatamente atrás dele,
  na mesma orientação, sem contato visual. O jogador vê ambos.
- A frase "Não olhe para trás" (in-game EN: "Don't look back.") deve fazer
  sentido pela posição dos corpos. Sem giro completo de Adam; pequenos gestos
  opcionais e pausa/silêncio. Frank fala baixo, levanta e sai; o controle
  de Adam é liberado conforme a abertura já aprovada.
- Preservar a silhueta oficial de Frank (baixo/largo, boné, jaqueta curta)
  e retrato; identificação inicial "Homem Desconhecido" (in-game inglês).
  Abertura próxima das 05h, iluminação discreta de madrugada/amanhecer;
  data exata e texto literal em revisão antes de alterar runtime.
- Bancos modulares e camadas de renderização simples, poses sentadas com
  âncoras fixas; corpos visíveis acima da caixa de diálogo. Sem novo sistema
  de câmera/cutscene.
- Aceite antes dos assets finais: concept do diálogo, comparação com sprites
  oficiais e captura em 960×540 e 640×480; sem clipping, posição e falante
  claros, piso contínuo. Leitura por player sem contexto: reconhece a igreja,
  identifica quem está atrás e entende a frase sem explicação. Validação em
  Unity/playtest ainda pendente.

## Cenas da v1
- Rua: névoa, café luz fria/fraca, placas in-game em inglês (BETTING etc.).
- Joalheria: cubículo pequeno/sujo, prateleiras vazias, joias visíveis no balcão,
  joalheiro idoso comum contido, diálogo EN "These pieces... I know these pieces."
- Vinheta vermelha quase imperceptível, só em gatilho (nome da vítima).

## Capa/pôster
- Direção aprovada: silhueta pequena na névoa, rua vazia, só o título.
- Sem joias (são só ponto de partida), sem tagline, sem contar o roteiro.
- Pôster vende um sentimento, não a história.

## Processo
- Mock/vídeo passa por agentes (direção/UI, crítico/psicólogo) e só entrega
  ao Gabriel quando concordarem: tato, dimensão, estrutura, formato de jogo.
- Critérios de reprovação já aprendidos: sorriso de vilão, escala grande ou
  inconsistente entre cenas, texto cortado, banco longe, sem prompt, caixa enorme.
- Vídeos gerados são MOCK de conceito, não o jogo real (sem código ainda).

## Protagonista OFICIAL (Gabriel aprovou opção 1, 2026-12-22)
- Endividado comum: alto magro, postura em C, cabeça baixa, mãos nos bolsos,
  casaco longo marrom-acinzentado gasto, barba rala, olheiras, cabelo mal cortado.
- Concept: concept-art/media-generation-character-concept-sheet-option-0-d01d3fbc-6f16-40ee-9978-45246690a4ee.webp
- Trava: curvatura sempre; ereto vira detetive noir = errado.
- Expressões: lógica da opção 2 (vergonha desviando olhar, sorriso forçado).
- Descartados: funcionário (genérico), oversized/cachecol (anti-herói).
- Screenshot rua aprovada como SENSAÇÃO ideal (Gabriel 2026-12-22): clima/escala
  são a meta; acabamento real no Unity será mais simples.
- IDIOMA IN-GAME: inglês (Gabriel 2026-12-23) — placas, UI, diálogos, prompts.
  Ex.: HOME / CAFÉ / BETTING / JEWELLERY / CHURCH; "E — Enter · FREE" na igreja.
  Documentos de trabalho seguem em pt-BR.
- MAPA V1 FECHADO (Gabriel 2026-12-23): rua horizontal lateral + interiores
  em cenas fixas (E na porta). Contínua sem corte = evolução pós-v1.
  Top-down descartado. Mapa funcional aprovado como base.
- GÊNERO (Gabriel 2026-12-23): investigativo / terror psicológico.

## Blockout Mercy
A nave, o mobiliário, a luz difusa e o primeiro plano da igreja são
camadas provisórias. O enquadramento lateral preserva a linha de piso
e a posição da porta. A iluminação matinal diferencia os planos sem
alterar o horário narrativo. As poses da abertura são provisórias.
