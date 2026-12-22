# Trilha paralela de backend — o diferencial do Gabriel

A ideia: o jogo é simples de propósito; a camada backend é onde a
experiência profissional dele vira diferencial de portfólio (Rota 1
gameplay × Rota 2 backend/IA). Regra de ouro: **backend só entra depois
que o jogo estiver jogável e publicado na versão local** — nunca trava
o jogo, nunca infla o escopo dele.

Nota: o conceito mudou de arena de score para jogo narrativo da culpa
(2026-12-22), então a peça principal deixou de ser leaderboard de
pontos e virou registro de escolhas — o backend entra no tema.

## Peça 1 — Registro de escolhas e finais (a principal)

- API REST mínima: `POST /choices` (escolhas-chave + final alcançado +
  versão do jogo, sem dado pessoal) e `GET /stats` (agregado:
  quantos mataram, quantos confessaram, distribuição de finais).
- Banco simples (SQLite/Postgres), hospedagem gratuita/barata a definir.
- O jogo mostra o agregado ao jogador no final ("72% mataram; 18%
  confessaram") — a culpa vira dado compartilhado.
- **O que ensina/prova:** contrato cliente-servidor em jogo real, CORS
  no WebGL, latência/erro de rede sem quebrar o gameplay (falhou?
  joga offline e tenta depois).

## Peça 2 — Validação/anti-abuso básico (onde ele brilha)

- Validação no servidor: payload plausível (combinação de escolhas
  possível, final compatível), rate limit por IP, rejeição de payload
  absurdo.
- Assinatura simples do payload (HMAC) — sabendo que chave no cliente
  WebGL não é segredo de verdade; documentar o limite no README.
- **Prova:** mentalidade de AppSec aplicada a jogos — ponte direta com
  a especialização em segurança.

## Peça 3 — Telemetria simples

- Eventos: partida iniciada/terminada, duração, onde o jogador parou.
- Uma consulta simples: "qual a duração média? onde abandonam?"
- **Prova:** decisão de design com dado, não achismo.

## Peça 4 — CI/build automatizado

- GitHub Actions: build WebGL a cada push na main (Unity via
  game-ci), artefato pronto para subir no itch.io.
- **Prova:** pipeline de entrega — raro em portfólio de iniciante.

## Ordem sugerida

1. Registro de escolhas (M4) → 2. Validação/anti-abuso → 3. CI →
4. Telemetria (só se sobrar fôlego; é a primeira a cortar).

Save na nuvem e contas de jogador ficam para o jogo de portfólio —
aqui, escolhas anônimas + final bastam.
