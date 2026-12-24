# Projeto Mercy — diagnóstico e proposta de slice

**Status** — As decisões criativas consolidadas estão em
[CONCEPT.md](CONCEPT.md) e [DECISOES.md](DECISOES.md). Gabriel autorizou o blockout da igreja. O restante do recorte e seus critérios continuam como propostas para aprovação.

## Base técnica inspecionada

Fonte local sincronizada com `48dc29b`. O M1 preservado em `3cf2fb3`
é a referência técnica. As revisões criativas posteriores estão nos
documentos. Esta leitura estática não testa a build publicada.

| Área | O que já existe | Lacuna e risco |
|---|---|---|
| Exploração | `Boot.unity` é a cena de entrada. `Exploration` troca vistas de igreja, rua e bar. A câmera acompanha a rua e fica fixa nos interiores. A troca de lugar salva estado e mantém o custo zero. | Hoje a vista troca um sprite de fundo. Camadas e microanimação podem ser adicionadas no blockout, preservando a geometria e a escala. Paralaxe na rua precisa de captura, clamping e teste de legibilidade. |
| Investigação e tempo | `GameState` centraliza blocos, evidências, rotas e persistência via `PlayerPrefs`/JSON no save `ogg.m1.v2`. Confirmar as pistas consome bloco. | `watchLead`/relógio ainda condicionam a evidência no M1, apesar do descarte no cânone. A pista substituta aguarda aprovação. Antes de mudar flags, decidir como ler saves antigos e impedir que percam rotas ou convertam uma pista descartada em fato novo. |
| Reflexão, bloquinho e confissão | O M1 exibe pensamentos temporários. `SliceDialogue` reúne entrada, regras situadas, falas e apresentação com `OnGUI`. Os testes do Editor cobrem o estado do M1. | Ainda não há seleção sistemática de reflexões por evidência e discernimento, bloquinho de fatos ou ação de confissão jogável. Duplicar flags entre tela e save cria divergência. Acrescentar esses conceitos diretamente ao controlador de diálogo aumenta acoplamento. |

## Divergências e pendências

- **Tema** — Os documentos antigos enquadram a obra pela culpa.
  Mercy estabelece a misericórdia como tema central. A culpa permanece
  como efeito narrativo e mecânico dentro da V1. O registro histórico
  permanece disponível.
- **Igreja** — O texto anterior restringia o local à confissão e dava
  como exemplo uma entrada paga. A visita é gratuita. O custo de um
  bloco para confessar permanece na regra vigente. As condições da
  reflexão ainda precisam ser especificadas, inclusive efeito e custo.
- **Abertura e evidência** — A disposição aprovada é Frank atrás de
  Adam. A build M1 mantém a encenação anterior e a pista do relógio
  descartada no cânone. Data exata, diálogo literal e pista substituta
  continuam pendentes. Não usar a aprovação visual para reabrir essas
  decisões.
- **Pecados e contrapontos** — Adam, Frank, Padre Gustav e dono do bar
  têm os papéis temáticos aprovados. Nenhuma associação adicional, fala,
  acontecimento ou entrada em cena foi definida aqui.

## Slice mínimo proposto

1. **Igreja e trecho de rua existente.** Fazer blockout da igreja com o
   enquadramento já aprovado e planos bem separados. Usar a rua como
   único teste de paralaxe. Usar uma microanimação para verificar a
   leitura de escala e profundidade. Reutilizar assets existentes ou
   provisórios e preservar a entrada gratuita.
2. **Uma descoberta no bar.** Usar o recibo da dívida já previsto no
   [mapa](MAPA-FUNCIONAL.md) como fato único. Registrar sua descoberta uma
   vez no estado existente e apresentá-la em um bloquinho
   compacto. O custo só deve aparecer se a ação correspondente tiver
   custo aprovado. Este recorte não substitui a prova do relógio no M1.
3. **Um retorno à igreja.** Comparar o mesmo ponto com e sem a descoberta
   e com contextos de discernimento testáveis, ainda a definir. Exibir
   uma reflexão condicional sem transformá-la em fato. Diferenciar a
   ação de confessar por texto e condição. Uma simulação reversível com
   dados de teste basta até o formato de confissão ser aprovado.

**Limite proposto** — Reutilizar igreja, rua e bar. Nenhuma nova rota,
final, associação, personagem em cena, barra de moralidade ou pacote.
Uma futura implementação pode derivar o bloquinho dos fatos persistidos
por ID estável e manter a seleção de reflexões isolada da interface.
A confissão deve ter entrada e transição próprias. Evitar reescrever o
estado, a câmera ou o diálogo inteiro para validar esse recorte.

**Aceite proposto** — Em 960 × 540 e 640 × 480, a cena deve ser legível
e as camadas não podem ocultar prompts. Andar e revisitar a igreja não
reduzem o saldo. Uma descoberta aparece uma vez no bloquinho após
repetição e recarga. Cenários com o mesmo fato e discernimento distinto
mostram a diferença esperada. Quem testa diferencia reflexão de
confissão. Preservar a regressão do M1 e o aceite humano já registrado.

**Próxima tarefa sugerida** — Aprovar e implementar só o blockout da
igreja na cena existente, com duas capturas de referência e regressão
de entrada/saída gratuita. Em paralelo documental, fechar qual fato
usaremos, o que muda a reflexão e como apresentar a confissão. Essa
separação mantém a pista substituta e mudanças de save fora do blockout.
