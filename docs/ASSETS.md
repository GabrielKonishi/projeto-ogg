# Inventário visual do Projeto OGG

| Arte | Origem e uso | Situação |
|---|---|---|
| Prancha de Adam e Frank | `concept-art/personagens-protagonista-apostador.png`, referência aprovada. `M1PortraitReference.png` usa uma cópia byte a byte para os retratos do M1. | Referência aprovada. Cópia preservada nesta integração. |
| Cenários e sprites provisórios | `game/Assets/ProjectOGG/Art` e `Resources`. Incluem igreja, rua, bar e poses do protótipo. | Preservados e usados na comparação visual. Atribuir origem por asset antes de reutilização fora da referência. |
| Igreja paroquial — prancha de três recortes | `concept-art/igreja-paroquial-direcao.png`, gerada com ChatGPT (imagem), 2026-12-23, direção de Gabriel. Referência conceitual, fora do Unity. | Aprovada por Gabriel. Personagens ilustrativos; termos/crédito a conferir antes de uso como asset final. |
| PixelLab | Regra de uso em `AGENTS.md`. Sem registro verificável por exportação nesta auditoria. | Termos, plano e crédito pendentes de confirmação por asset. |

Para assets novos, anotar fonte e autor, arquivo de origem, ferramenta e
licença ou termos aplicáveis, crédito, data e aprovação visual. Manter
`.meta` junto de cada arquivo dentro de `game/Assets`. Ao mover ou
renomear, mover também o metadado existente para conservar seu GUID.
Use a prancha aprovada e as capturas em 960 × 540 e 640 × 480 como
referências de leitura. A direção visual em vigor está no AGENTS e em
[DIRECAO-VISUAL.md](DIRECAO-VISUAL.md).

- `game/Assets/ProjectOGG/Resources/MercyChurch/` reúne as camadas
  originais e a pose sentada provisória de Adam, desenhadas para o
  blockout com base na direção aprovada. O concept e os sprites
  anteriores permanecem preservados. Sem assets de terceiros adicionados.
