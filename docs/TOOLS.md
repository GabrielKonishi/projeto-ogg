# Ferramentas — Microjogo 1 (APROVADAS por Gabriel em 2026-12-22)

## Jogo (cliente)
- Unity LTS (via Unity Hub) + C# — engine com mercado JP/EUA
- VS Code + extensão Unity da Microsoft
- Builds: WebGL (itch.io) e Windows
- Arte/som: formas simples + assets gratuitos (ex.: Kenney, conferir licença)

## Backend (servidor)
- C# / ASP.NET Core (Minimal API) — mesma linguagem do cliente;
  servidor de jogo no Japão usa muito C# (ex.: MagicOnion)
- Banco: SQLite no começo → PostgreSQL se crescer
- Docker para rodar igual em qualquer lugar
- Hospedagem: definir na fase do backend (opção gratuita/barata)

## Processo
- Git + GitHub (repo público = portfólio), .gitignore padrão de Unity
- GitHub Actions: testes + build a cada push
- itch.io: publicação do jogo (WebGL)
- Codex no PC: implementa em tarefas pequenas; Gabriel dirige e audita
  (decidido 2026-12-22)

## Fora por enquanto
Unreal/Godot, multiplayer em tempo real, contas de jogador completas,
assets pagos, loja mobile.
