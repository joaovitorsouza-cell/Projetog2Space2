# Space Escape

Jogo 2D feito na Unity pelo grupo: Mateus Santana Machado, Arthur Garcez de Moraes Carvalho, Guilherme Figueiredo Malaquias e João Vitor Santos Souza.

## Como abrir

1. Instale a Unity **6000.6.0f1** pelo Unity Hub (Installs → Install Editor → Archive, se ela não aparecer na lista).
2. No Unity Hub, clique em **Add → Add project from disk** e escolha esta pasta.
3. Abra a cena `Assets/Scenes/Menu` e aperte **Play**.

## Controles

| Tecla | Ação |
|-------|------|
| WASD ou setas | Mover a nave |
| Espaço (segurar) | Atirar |
| Shift | Teleporte curto (recarga de 5 segundos) |

## Como funciona

Sobreviva aos meteoros até o portal carregar. Quando aparecer **PORTAL PRONTO!**, entre no portal para ir ao próximo setor. Depois do terceiro setor você chega à base.

## Scripts

Os scripts do jogo estão em `Assets/Scripts`. A pasta `Assets/Editor` tem os testes e um gerador que montou as cenas, os prefabs e as imagens.

Para trocar uma imagem, basta substituir o arquivo em `Assets/Sprites` mantendo o mesmo nome. Os valores das fases (tempo do portal, quantidade e velocidade dos meteoros) ficam no prefab `Assets/Prefabs/GameManager`, e dá pra mudar pelo Inspector.

**Atenção:** o menu **Space Escape → Gerar Projeto** apaga e recria todas as cenas, prefabs e imagens. Use só se quiser voltar o projeto ao estado original.

Dica: no Windows, apertar Shift 5 vezes seguidas abre a janela de "Teclas de Aderência". Se ela aparecer, clique em "Não".
