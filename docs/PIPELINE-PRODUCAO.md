# Pipeline de produção — Projeto OGG

Práticas aprovadas por Gabriel em 2026-12-24, aplicadas sob demanda às
tarefas existentes da V1. Não são novos marcos, mecânicas, ferramentas
ou autorização de implementação. Prioridade: gameplay > visual mínimo >
história nova. Escopo travado e aceite por etapa continuam em vigor.

## Fluxo por cena
1. Intenção narrativa e concept aprovada; definir a ação/efeito esperado.
2. Blockout jogável com escala, PPU, câmera, piso, colisões e interação
   existentes; verificar circulação e diálogo antes da arte definitiva.
3. Produção seletiva de camadas e poses; integrar incrementalmente,
   preservar escala, paleta, identificadores e metadados.
4. Polimento apenas onde comunica estado, atmosfera ou legibilidade.
5. QA proporcional (incluindo captura nas resoluções de referência e
   revisão independente por build); validar consequências percebidas.

## Regras técnicas
- **Cenários**: fundo contínuo pintado, plano jogável (piso/props),
  primeiro plano/oclusão seletiva e atmosfera. Separar somente o que
  interage, muda, anima, oclui ou é reutilizável; nunca tileset nem
  decomposição de cada detalhe. Consistência de câmera, PPU, pixel grid,
  paleta, pivôs e ordenação; preservar GUID e origem/licença por asset.
- **Animação**: biblioteca mínima por personagem; reutilizar sprites,
  clipes e controladores existentes quando aplicável. Aprovar pose antes
  de animar, uma por vez; preservar as silhuetas oficiais. Incluir só
  movimentos exigidos pelo roteiro e as interações já aprovadas.
- **Atmosfera**: névoa na rua, luz/partículas discretas e pequenos
  movimentos quando servirem ao tom. Preferir URP 2D e componentes
  existentes, sem efeitos caros, shaders customizados ou câmera nova.
  Não esconder pistas, prompts ou expressões.
- **NPCs**: reações perceptíveis às flags e consequências já existentes
  (fala, postura, distância, silêncio ou ausência conforme roteiro);
  fallback neutro e comportamento determinístico/testável. Sem LLM
  em runtime, medidor de culpa, novo sistema de memória, árvore de
  estados paralela ou novas ramificações. Contra-chantagem não aumenta culpa.
- **Áudio**: ambiências e efeitos diegéticos simples (passos, madeira,
  ruído industrial, bar) e silêncio intencional; reaproveitar o sistema
  de áudio existente se houver, sem trilha intrusiva. Não criar uma
  infraestrutura nova além do mínimo do escopo aprovado; revisar volume,
  sobreposição de loops e créditos/licenças.
- **Escopo**: se algo só se justifica ampliando mapa ou mecânica, cortar
  ou adiar. Novas instalações, MCPs e gastos continuam sujeitos a
  autorização específica; nenhuma migração de engine ou pipeline 3D.

## Aplicação da direção Mercy
- Planejar a composição e a leitura ambiental no blockout. Usar camadas,
  iluminação, paralaxe e microanimação apenas no que reforça a cena.
  Reaproveitar enquadramentos laterais, paleta e recursos existentes.
- Apresentar uma pista útil por ponto de interação. Fontes alternativas
  permanecem válidas quando evitam bloqueio. O bloquinho deve consolidar
  o mesmo fato uma vez, sem repetir a exposição.
- Separar fatos descobertos, reflexões dependentes de evidência e
  discernimento e a opção de confessar. Priorizar a interface mínima
  necessária. O modelo de interação ainda precisa de aceite.
- Visitas à igreja têm custo zero. A confissão mantém o custo já aprovado
  de um bloco até decisão explícita em contrário.

## Aceite mínimo
- Blockout: entrada/interação/saída funcionam conforme a cena e custos existentes.
- Imagem: 960×540 e 640×480, silhuetas e falante legíveis, sem clipping,
  sobreposição indevida, piso interrompido ou escala inconsistente.
- Consequências: testar flags pertinentes em ambos os estados, recarga
  e rotas já existentes quando afetadas. No playtest cego, jogador
  reconhece efeito e ação que o provocou sem barra/explicação externa;
  manter critério M1 de 2/3 em 30s. Não inventar resultado de playtest.
- Áudio: sem duplicação abrupta de loops ou efeitos excessivos.
- WebGL: não introduzir regressão demonstrável; aproveitar runner
  batchmode/replay e testes proporcionais. Documentar só o executado;
  sem build para documentação.

Referência de inspiração (transcrição consultada, não reprodução integral):
[Eduardo Bomerich — Manual de Criação](https://youtu.be/N0OeA-aZ-XM).
Trechos: 1:43 (decomposição), 5:05 (animações), 8:13 (blockout),
10:11 (atmosfera), 12:29 (comportamento), 17:18 (áudio).
Adaptado ao projeto após revisão de arte, Unity e player/crítico simulado.
As técnicas são independentes das ferramentas 3D usadas no vídeo.
