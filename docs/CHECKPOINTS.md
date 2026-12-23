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
- **Pendências** — Conferir o commit no GitHub após o push.
- **Próxima ação** — Retomar M0.3 pelo checkpoint do M0.2.
