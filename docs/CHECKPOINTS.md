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
- **Pendências** — Aceite de compreensão em até 30 s com jogador humano novo e validação publicada pelo Merlin.
- **Próxima ação** — Gabriel repassa o ZIP para Merlin. Retomar M0.4 após o aceite da cena.
