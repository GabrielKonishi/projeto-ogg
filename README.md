# Projeto OGG — microjogo 1 (codinome)

> Status (2026-12-22): **ferramentas aprovadas** (Unity + C# no jogo,
> ASP.NET Core no backend — ver `docs/TOOLS.md`); **formato aprovado**
> (jogo narrativo 2D em cidade pequena com névoa, culpa como mecânica,
> inspirado em *Crime e Castigo*); **v1 aprovada: arco de 3 dias**
> resolvendo a primeira testemunha, expandir depois para 4 pessoas /
> 7 dias. Confissão sempre disponível, sem medidor/barrinha de culpa.
> Prazo da v1 aprovado: 29/jun à noite → 2/jul às 20h, 8 blocos livres;
> abertura na igreja; joalheiro como pressão secundária. A lista fechada
> da v1 (`docs/V1-TRAVADA.md`) foi **TRAVADA por Gabriel em 2026-12-23**:
> ideia nova só entra substituindo algo da lista, nunca somando.
> Este repo nasce público no GitHub como peça de portfólio; o jogo
> publica no itch.io (WebGL). Atualização 2026-12-23: formato do mapa
> fechado — rua horizontal lateral + interiores em cenas fixas (E na
> porta); **in-game em inglês** (placas, UI, diálogos, prompts;
> documentos de trabalho em pt-BR). Fichas de personagem
> (`docs/FICHAS-PERSONAGENS.md`) fechadas como base em 2026-12-23,
> incluindo vítima Nell Hart e a mecânica de matar como processo
> (buscar arma, oportunidade, ocultar; dicas como pensamento dele;
> level design só com o jogo em andamento).

## O que é

Jogo narrativo curto em Unity/C#: matar resolve o problema fácil — e
cobra depois. Culpa como mecânica, não como texto: o mundo lembra,
opções somem, pessoas se afastam. Feito para provar o ciclo completo:
conceito → protótipo → produção → QA → publicação. É o microjogo 1 da
Fase 1 (2–3 microjogos publicados) da estratégia de ingresso em game
dev do Gabriel.

## Estrutura do repositório

```
projeto-ogg/
├── README.md            ← este arquivo (vitrine do portfólio)
├── AGENTS.md            ← contexto pro Codex (ler antes de qualquer tarefa)
├── docs/
│   ├── CONCEPT.md       ← conceito aprovado + decisões (histórico incluso)
│   ├── V1-TRAVADA.md    ← lista fechada da v1 (TRAVADA 2026-12-23)
│   ├── DECISOES.md      ← registro de decisões/modificações (toda mudança entra aqui)
│   ├── MAPA-CONSEQUENCIAS.md ← escolhas × consequências (apostador + joalheiro)
│   ├── MAPA-FUNCIONAL.md ← lugares × blocos × rotas (base de trabalho)
│   ├── DIRECAO-VISUAL.md ← tom, escala, encenação, idioma in-game
│   ├── FICHAS-PERSONAGENS.md ← backgrounds (base fechada 2026-12-23)
│   ├── AGENTES.md       ← agentes que o Codex deve criar e quando consultar
│   ├── ROADMAP.md       ← fases até publicar no itch.io
│   ├── CODEX-PROMPT.md  ← prompt pronto da primeira sessão do Codex
│   ├── TOOLS.md         ← ferramentas aprovadas
│   ├── BACKLOG.md       ← tarefas em milestones, com critério de pronto
│   ├── BACKEND-TRACK.md ← trilha paralela de backend (diferencial)
│   └── DEBATE-CRIME-E-CASTIGO.md ← debate literário/design/mercado
├── concept-art/         ← imagens de referência (clima, mapa, escala)
├── game/                ← Unity 6000.7.1f1, URP 2D
└── backend/             ← intenção da API pós-publicação
```

## Como jogar

_(preencher após o protótipo: link do itch.io, controles, GIF)_

## O que este projeto prova

- Jogo Unity/C# completo e publicado (menu, save, som, build WebGL)
- Design de sistema: consequência/culpa como mecânica explicável
- Camada backend própria: registro de escolhas/finais com API,
  validação e testes
- Processo: escopo travado, commits pequenos, devlog e postmortem

## Retomar o desenvolvimento

Consulte [o checkpoint](docs/CHECKPOINTS.md) e [as decisões](docs/DECISOES.md).
Abra `game/` no Unity 6000.7.1f1 com WebGL Build Support e selecione
`Assets/ProjectOGG/Scenes/Boot.unity`. Use A/D ou as setas para caminhar e E perto da
porta para entrar ou sair. Dentro da igreja, E também abre a conversa
quando aparecer TALK. Use 1 para perguntar, 2 para sair ou Esc para
fechar a conversa. Essas ações são gratuitas.

Para compilar a versão de desenvolvimento, feche o projeto no Editor e
execute na raiz do repositório com `UNITY` apontando para o executável do Editor.

```sh
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD/game" -buildTarget WebGL -executeMethod WebBuild.Run -logFile -
python3 -m http.server 8000 --bind 127.0.0.1 --directory game/Builds/WebGL
```

Abra `http://127.0.0.1:8000` e clique no jogo. Confira que E longe da porta não troca o cenário. Caminhe até a porta à direita, segure E e confirme uma única saída. Siga à esquerda até HOME e volte até CHURCH. Aperte E novamente para retornar. A câmera acompanha a rua e fica fixa dentro da igreja.
