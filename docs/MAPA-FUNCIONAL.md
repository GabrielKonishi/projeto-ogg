# Mapa funcional da v1 — Projeto OGG (base de trabalho, 2026-12-23)

> Formato fechado pelo Gabriel em 2026-12-23: rua horizontal lateral +
> interiores em cenas fixas (E na porta). In-game em inglês
> (HOME / CAFÉ / BETTING / JEWELLERY / CHURCH); este documento segue
> em pt-BR. Conteúdo funcional segue ajustável com aprovação dele.
> Base: consenso dos especialistas em 2026-12-22 — mapa como diagrama
> de pressões, não cidade bonita; função antes de personalidade e arte.

## Regra de distância

Rua única: **casa — café — bar de apostas — joalheria — igreja**.
Andar entre lugares **não gasta bloco**; gastar bloco é **agir**
(conversar a fundo, investigar, vender, seguir, esperar). Custo sempre
visível antes de confirmar. Igreja numa ponta (confissão/fuga), casa na
outra (descanso/culpa); café e bar no meio, onde a informação circula.

## Os 8 blocos

29/jun à noite: horário do protótipo M1, substituição narrativa aprovada
para ~05h da manhã seguinte ao crime. Data exata pendente de confirmação;
não alterar calendário/runtime antes de alinhar com Gabriel. A abertura
continua cena fixa, gratuita.
Blocos livres: 30/jun manhã/tarde/noite, 1/jul manhã/tarde/noite,
2/jul manhã/tarde = **8**. Prazo: 2/jul às 20h.

## Lugares: função, janela, o que mora ali

| Lugar | Função dramática | Janela | Pista / ação |
|---|---|---|---|
| Casa | Não dormir; consciência | Qualquer | Esconder joias; preparar confronto; dormir encerra o dia |
| Café | A ausência da vítima | Manhã/tarde | Ouvir conversa: apostador deve e foi visto discutindo (pista 1) |
| Bar de apostas | Onde a dívida mora | Tarde/noite | Observar: recibo da dívida do apostador (pista 2); perguntar = risco de suspeita (discernimento avisa) |
| Joalheria | Crime vira dinheiro | Manhã/tarde (fecha à noite) | Vender joias → joalheiro reconhece → um serviço, uma vez |
| Igreja | Visita gratuita, reflexão e confissão | Qualquer | Reflexão depende de pistas e discernimento. Confissão é uma ação distinta, sempre disponível (1 bloco); não resolve o prazo, encerra/alivia. |

Regra: lugar que não muda uma decisão não existe. Café não tem arco da
irmã na v1 (estacionada) — só ausência percebida e informação indireta.

## Rotas conferidas nos blocos (custo total)

- **Contra-chantagear — 5:** ouvir no café (1) → observar no bar (1) →
  pegar/confirmar o recibo (1) → preparar em casa (1) → confrontar o
  apostador à noite (1). Pista 1 aparece até o 2º bloco livre: a saída
  existe no mundo antes de existir no menu.
- **Pagar — 5:** joalheria avalia as joias (1) → aceita o serviço (1) →
  executa o serviço (2) → recebe e paga o apostador (1).
- **Matar — 4 (mais rápida de propósito, saída tentadora):** seguir o
  apostador (1) → preparar (1) → esperar a janela da noite (1) → ato e ocultação obrigatória em sequência (1 bloco no total).
- **Confessar — 1**, sempre disponível, nunca some do menu.

Sobram 3 blocos de folga para exploração e erros. Erro custa bloco ou
fecha uma porta, nunca trava o jogo: sem dinheiro e sem
contra-chantagem, restam confessar ou a derrota pelo prazo — derrota é
conteúdo, não beco sem saída.

## Matriz "quem sabe o quê" (estado inicial)

| Quem | Sabe do crime | Sabe das joias | Suspeita |
|---|---|---|---|
| Protagonista | Sim (autor) | Sim (enterradas; sabe onde estão) | — |
| Apostador | Sim (viu corpo; não o ato) | Sim (deixou as joias no local) | Adam, por indícios |
| Joalheiro | Não | Ainda não (reconhece ao ver) | Só após a tentativa de venda |
| Café/cidade | Não | Não | Ausência da vítima começa a ser notada |

Clara, irmã de Nell, mora separada e está viajando. A recuperação das joias
na exploração deve usar o escopo e os custos já aprovados; apresentação
exata pendente, sem criar sexto lugar.

Esta matriz é o documento anti-furo do roteiro e vira direto o
`GameState` no código. Atualizar a cada escolha no design dos diálogos.

## O que este mapa NÃO decide

Motivações fechadas (fichas: quer/teme/sabe/esconde/cobra/se ignorado),
diálogos, forma exata do serviço do joalheiro e do final da confissão.
Ordem proposta: aprovar este mapa → fichas curtas → diálogos por último.

## Limite do prazo

Em 2/jul às 20h, aplicar primeiro o efeito da ação que acaba exatamente
nesse horário. Em seguida, verificar se o prazo continua pendente.
