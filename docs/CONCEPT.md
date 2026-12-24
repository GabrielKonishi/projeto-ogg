# Conceito — Projeto OGG (microjogo 1)

> Status (2026-12-22): codinome **Projeto OGG** (não "Sete Dias" —
> esse nome foi descartado pelo Gabriel; é como Projeto OGG que ele
> cria o projeto no Codex). Ferramentas **APROVADAS** (ver `TOOLS.md`).
> Formato **APROVADO**: jogo narrativo 2D em cidade pequena com névoa,
> culpa como mecânica. **V1 APROVADA: arco de 3 dias** resolvendo a
> primeira testemunha (o apostador), publicável no itch.io; expandir
> depois para as 4 pessoas / 7 dias. Confissão sempre disponível, sem
> medidor de culpa. Setup do zero: o PC do Gabriel será formatado.
> Seções antigas abaixo são histórico; valem as seções "APROVADO".

## Direção atual aprovada — Projeto Mercy (2026-12-24)

Misericórdia é o tema central. A culpa continua relevante para as
consequências e o discernimento dentro do escopo aprovado. Os sete
pecados capitais informam as motivações como fundo narrativo da obra.
Adam expressa orgulho. Frank expressa luxúria pela busca de prazer
através dos jogos. Padre Gustav e o dono do bar são contrapontos morais.
As demais associações e personagens seguem em definição. O nome Mercy
identifica esta direção na documentação. O repositório e o runtime
continuam com seus identificadores existentes.

Os pilares mecânicos são culpa, discernimento, consequências e transformação
progressiva da personalidade de Adam. Culpa, discernimento e dessensibilização
são características distintas, sem medidores visíveis. Discernimento alto
preserva a avaliação de riscos e o controle das escolhas. No nível
intermediário, Adam percebe gradualmente menos riscos e alternativas
prudentes. No nível baixo, pode agir por impulso e perder parte do controle
em interações específicas. Adam não pode atingir o nível baixo no arco
inicial de Frank.

A imprudência pode render um benefício inesperado, informação inútil ou
uma consequência negativa. O resultado respeita o contexto narrativo,
o estado do mundo e as características dos NPCs. A progressão psicológica
completa fica para uma implementação posterior. O escopo travado da V1
continua vigente.

Visitar a igreja é gratuito. Reflexões dependem das pistas descobertas
e do discernimento do jogador. O bloquinho registra fatos descobertos.
Reflexão e confissão são ações distintas. Evitar pistas repetitivas e
interfaces desnecessárias. Ver [V1-TRAVADA.md](V1-TRAVADA.md) para o recorte.

## Direção aprovada — base histórica

- **Não é jogo de ação:** sem dash, sem arena. O "Desvia!" anterior foi
  descartado pelo Gabriel (passivo demais; dash não cria peso).
- **Matar é possível — e tentador:** resolve o problema de forma fácil e
  rápida. Se matar não resolvesse nada, não haveria culpa, só proibição.
- **O porquê importa:** o jogador precisa ter um motivo compreensível
  para matar, como Raskólnikov tinha a teoria dele.
- **Culpa é mecânica, não texto:** nada de diálogo dizendo "você se
  sente culpado". O sistema faz o jogador sentir: o mundo lembra,
  opções somem, pessoas se afastam, a paz acaba.
- **Punição não é tirar vida:** é perder opções, pessoas e paz — a
  definir no formato escolhido.
- **Princípio inegociável:** nunca matar sem consequência.
- **Confessar** é candidato a coração do jogo: o jogador escolhe a
  punição para aliviar o peso. A confirmar no formato.
- Não é adaptação do livro (Gabriel nem terminou de ler — sem spoiler
  do final); é o tema: justificativa → ato → culpa → paranoia →
  confissão.

## Formatos candidatos (histórico — Sete Dias foi o escolhido)

1. **Sete Dias** (recomendado): cada dia, um problema. Matar resolve
   fácil; não matar custa tempo/dinheiro/relação. A culpa muda o que
   dá para escolher depois. Finais: confessar, fugir ou quebrar.
   Sessão ~15 min.
2. **O Interrogatório:** você já matou; um investigador conversa com
   você e a culpa vira vontade crescente de confessar contra a sua
   estratégia.
3. **Um Dia que Repete:** o mesmo dia volta; matar muda o dia seguinte
   para pior. Sair do loop exige não matar — ou confessar.

## Escopo travado — FORA do jogo

Ação/combate, dash, multiplayer, mapa aberto/mundo aberto, inventário
complexo (só evidências simples), arte customizada/anime, adaptação
literal do romance, sermão/moralismo em texto, medidor visível de culpa.
Ideia nova entra na lista de ideias, não neste jogo.

## Critério de corte

Feature que não serve a "matar resolve, mas cobra" sai, sem discussão.
Se em 30 segundos o jogador não sentir o custo de matar, o tema virou
enfeite — cortar texto e reforçar a mecânica.

## Formato APROVADO 2026-12-22 — Sete Dias
- Abertura: logo após a primeira morte, com testemunha. Motivo: dinheiro/dívida
  (como Raskólnikov e a agiota). Todo dia decidir matar ou deixar viver.
- Círculo social da vítima sente falta até entender que ela morreu.
- Nome da vítima citado na tela = vinheta vermelha pulsante (coração acelerado).
- Punição: perder opções, pessoas e paz; o mundo lembra.
- Visão: 2D (clima aprovado); plataforma nas ferramentas aprovadas: itch.io primeiro (Steam depois, opcional).

## Atualização 2026-12-22 — gameplay de exploração (Gabriel)
- 2D aprovado pelo clima da concept art do café.
- NÃO virar visual novel/conversinha: personagem anda por cidade pequena
  (clima Silent Hill, sem mundo aberto).
- Contra-chantagem: testemunha do primeiro crime tem um podre (traição,
  dívida de aposta...); andando pela cidade, jogador acha evidências e
  pode usar: "se você contar, cai junto comigo". Motivos precisam se alinhar.

## Desenho APROVADO 2026-12-22 — cidade pequena + contra-chantagem
- Contra-chantagem NÃO aumenta culpa: é defesa, reduz o poder da testemunha.
- Dia dividido em blocos de tempo (estilo Blood of Dawnwalker); cada ação gasta 1 bloco.
- Prazo: testemunha exige pagamento até 20h; sem dinheiro e sem contra-chantagem,
  ela entrega o jogador à polícia = derrota.
- IDEIA SALVA PRA DEPOIS: com muitas mortes, polícia investiga um serial killer
  sem saber o rosto; investigação avança em paralelo. Fora do escopo inicial.

## Processo e direção visual (Gabriel, 2026-12-22)
- A cada decisão: consultar game designer + crítico + advogado do diabo
  + designer UI/UX.
- Escala (UI/UX): personagem com 1/3 a 1/4 da altura da fachada térrea,
  andando perto das vitrines/prédios, rua como primeiro plano escuro;
  prompt de interação junto à porta (ex.: "E — Entrar · 1 bloco").
- Protagonista NÃO é bonito/anime: é um cara acabado, sem dinheiro, que matou por isso.
- Concept art deve ficar perto do gráfico real do jogo (formas 2D simples).

## Decisões 2026-12-22 (Gabriel)
- Codinome do projeto: **Projeto OGG** (não "Sete Dias"). É com esse nome
  que ele cria o projeto no Codex.
- Concorda com o advogado do diabo: não é microjogo; v1 enxuta primeiro.
- Concorda com o crítico: confissão sempre disponível, sem medidor de culpa.
  Como a confissão funciona/encerra (final na cadeia?) — a pensar.
- Designer: precisa ação/jogabilidade, não só conversa.

## Pessoas-"boss" (proposta dos agentes, 2026-12-22 — aprovada abaixo)
- Designer + crítico: 4 no jogo completo. 1) apostador/testemunha (v1, 3 dias);
  2) irmã da vítima (quer verdade, sem preço); 3) agiota (cobra lealdade);
  4) vizinho policial aposentado (paranoia, sem prova). Cada um bloqueia a
  ferramenta do anterior; resolver um alimenta o próximo (rede, não fases).
- Advogado do diabo: teto duro 3; 4ª só como expansão pós-lançamento.
  Cada pessoa = 3–5 cenas, 800–1.500 palavras, 8–12 flags.

## APROVADO 2026-12-22 — 4 pessoas no jogo completo
Apostador (v1) → irmã → agiota → vizinho policial aposentado (final interno).
Curto, intimista, cara de cidade pequena, clima Silent Hill.

## IDEIA FUTURA (Gabriel, 2026-12-22) — culpa reduz opções
Quanto maior a culpa, menos discernimento: opções do jogador vão sumindo
até sobrar só matar, a saída mais simples. Não é v1; guardar pra depois.
Toda ideia nova do Gabriel passa pelos agentes (designer/crítico/diabo/UI-UX).
Observação visual: personagem grande demais vs estabelecimento; menor e
mais perto dos prédios.

## DECIDIDO 2026-12-22 — autoria do núcleo
Codex implementa em tarefas pequenas; Gabriel dirige e audita.
Supersede a regra antiga de Gabriel digitar o núcleo.

## Filosofia de aprendizado (Gabriel, 2026-12-22)
Foco dele: entender o que um desenvolvedor faz na era da IA — decisões,
arquitetura, backend, saber o que pedir (testes de regressão etc.).
Quem digita o código é o Codex; Gabriel dirige, decide e audita.

## CORREÇÃO 2026-12-22 — prazos e bola de neve (Gabriel)
- Prazo NÃO é só "20h": é data + hora (exemplo dele: história começa
  29 de junho; apostador quer resposta até 3 de julho às 20h). Mecânica
  reutilizável pros outros personagens quando fizer sentido.
- Nesse intervalo: achar contra-chantagem OU conseguir o dinheiro.
- Bola de neve estruturada: dinheiro veio das joias roubadas; pra pagar,
  precisa vender ao joalheiro; joalheiro reconhece as joias da dona morta
  → nova pressão. Cada solução gera o próximo problema, com prazos e
  buracos de roteiro controlados — precisa organização de continuidade.

## Ideias 2026-12-22 (Gabriel) — joalheiro e interface
- Joalheiro sabe das joias; não pede dinheiro, pede SERVIÇO/outro crime
  (pode forçar matar de novo) → culpa aumenta. Bola de neve moral.
- Interface estilo Persona: data + hora visíveis, aviso na consciência do
  protagonista ("faltam X horas pra responder o apostador").
- Agente de roteiro/continuidade: enxergar furos e sugerir, não só auditar.
- RESOLVIDO 2026-12-22: SEM barrinha de culpa na tela (Gabriel: barrinha
  pareceria "quanto ainda pode matar"). Culpa é interna e aparece no estado
  mental dele (postura, frases, opções desbotando) — agente psicólogo valida.

## Abertura e discernimento (Gabriel, 2026-12-22)
- Abertura: protagonista vai à IGREJA tentar confessar pela alma (roteiro,
  não mecânica); apostador o cerca lá, diz que sabe, dá o prazo.
- Depois: explorar mapa (casa, bar...), preparar matar ou achar algo contra ele.
- Discernimento = autojulgamento: com discernimento, ele percebe quando uma
  ação levanta suspeita (ex.: perguntar do apostador pra alguém); perdendo
  discernimento, perde essa capacidade. Mecânica candidata.
- Gabriel cheio de ideias: agentes devem travar v1 sólida; resto estaciona.

## Prazo APROVADO 2026-12-22 (Gabriel)
29/jun à noite (confronto na igreja) → 2/jul às 20h; 3 blocos/dia
(manhã/tarde/noite), 8 blocos livres. Rotas: contra-chantagear 5,
pagar 5, matar 4, confessar 1. Pista da contra-chantagem até o 2º bloco
livre; custo de cada ação visível antes de confirmar. (3/jul era só
exemplo dele; o designer calculou e ele aprovou 2/jul.)

## V1 — lista fechada PROPOSTA, aguardando aprovação do Gabriel
Ver `docs/V1-TRAVADA.md` (abertura na igreja, 5 lugares, 4 rotas,
discernimento mínimo, estacionados). Só vira trava quando ele aprovar.
Mapa de consequências da v1 (apostador + joalheiro):
`docs/MAPA-CONSEQUENCIAS.md`. Agentes do Codex: `docs/AGENTES.md`.
