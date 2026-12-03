# Space Escape Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Entregar um projeto Unity 2D completo do jogo Space Escape, que abre e roda do Menu até a Vitória sem nenhuma montagem manual no editor.

**Architecture:** Os scripts do jogo ficam em `Assets/Scripts`, escritos no estilo de aluno do projeto do professor (`C:\Users\joaov\recon\aventureiro\Assets\Scripts`): português, campos públicos e `[SerializeField]`, singleton `GameManager`, tags e `OnTriggerEnter2D`. Um script de editor em `Assets/Editor/GeradorProjeto.cs` (fora da regra de estilo) gera de forma idempotente os sprites, o asset de input, os prefabs, as 6 cenas e o Build Settings, e é executado em batchmode. Os testes são EditMode, ficam em `Assets/Editor/Testes` (assembly `Assembly-CSharp-Editor`, sem asmdef, para enxergar os tipos do jogo) e usam `[UnityTest]` com `EnterPlayMode` quando precisam de cenas.

**Tech Stack:** Unity 6000.6.0f1, URP 2D, Input System 1.18 (Player Input → Invoke Unity Events), uGUI com `UnityEngine.UI.Text`, Unity Test Framework.

**Spec:** `docs/superpowers/specs/2026-11-06-space-escape-design.md`

## Global Constraints

- Raiz do projeto: `C:\Users\joaov\Projetos\SpaceEscape`. Unity: `"C:/Program Files/Unity/Hub/Editor/6000.6.0f1/Editor/Unity.exe"` (abaixo, `$UNITY`).
- Comando de testes (sem `-quit`): `"$UNITY" -batchmode -projectPath C:/Users/joaov/Projetos/SpaceEscape -runTests -testPlatform EditMode -testResults C:/Users/joaov/Projetos/SpaceEscape/Logs/testes.xml -logFile C:/Users/joaov/Projetos/SpaceEscape/Logs/testes.log`. O comando passou quando o código de saída é 0 e `testes.xml` mostra `failed="0"`.
- Comando do gerador: `"$UNITY" -batchmode -quit -projectPath C:/Users/joaov/Projetos/SpaceEscape -executeMethod GeradorProjeto.GerarTudo -logFile C:/Users/joaov/Projetos/SpaceEscape/Logs/gerador.log`. Passou: saída 0 e o log sem `error CS` / `Exception`.
- Scripts de jogo: nomes de classes, métodos, variáveis e comentários **em português**. Só os recursos usados pelo professor mais o básico (`Instantiate`, `Destroy`, `Time.deltaTime`, `Random.Range`, `Mathf.Clamp`, `Camera.main`). **Proibido** nos scripts do jogo: coroutines, eventos/delegates C#, LINQ, ScriptableObjects, pooling, interfaces, herança própria.
- Input: `activeInputHandler: 1` (só Input System), como no professor.
- Cenas e nomes exatos: `Menu`, `Fase1`, `Fase2`, `Fase3`, `GameOver`, `Vitoria`, nessa ordem no Build Settings.
- Tags: `Player`, `Meteoro`, `Finish` (portal), `Tiro`.
- Valores por fase (Fase1/Fase2/Fase3): tempo do portal 30/40/50 s; intervalo dos meteoros 1,2/0,9/0,6 s; velocidade dos meteoros 3/4,5/6; cor do fundo verde/azul/rosa.
- Nave: 3 vidas (reinicia em cada fase); intervalo do tiro 0,25 s (segurar Espaço dispara continuamente); invulnerabilidade de 1,5 s depois do dano, piscando; teleporte instantâneo de 3 unidades, recarga de 5 s, invulnerável por 0,3 s depois do salto; parada → teleporta para cima.
- Sem som, sem pontuação, sem save. Sem assets de terceiros.
- Commits pequenos, terminando com `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Nada de push.

## Review Focus

1. Nave na borda da tela teleportando para fora → o destino fica preso dentro da tela (teste na Task 3).
2. Dois meteoros batendo no mesmo instante → perde só 1 vida (teste na Task 3).
3. Entrar no portal ainda carregando → nada acontece (teste na Task 4).
4. Jogar de novo depois do Game Over → começa a Fase1 com 3 vidas e só um GameManager na cena (teste na Task 7).
5. Abrir uma fase direto no editor (sem passar pelo Menu) → a fase funciona com os valores certos dela (teste na Task 7).

---

### Task 1: Projeto base que compila e roda testes

**Files:**
- Create: `.gitignore` (Unity padrão: `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build/`, `*.csproj`, `*.sln`), `LEIA-ME.md`
- Copy from `C:\Users\joaov\recon\aventureiro`: `Packages/manifest.json`, `ProjectSettings/` (todo), `Assets/Settings/` (URP, Renderer2D, volume, templates)
- Create: `Assets/Editor/Testes/TesteProjeto.cs`

**Interfaces:**
- Produces: projeto Unity que abre em 6000.6.0f1 e o comando de testes funcionando.

- [ ] **Step 1:** `git init` na raiz (a pasta `docs/` já existe) e criar o `.gitignore`.
- [ ] **Step 2:** Copiar os arquivos do professor listados acima. Apagar `Assets/Settings/InputSystem_Actions.inputactions*`, porque vamos usar um asset próprio. Em `ProjectSettings/ProjectSettings.asset`, trocar `productName` para `Space Escape` e `companyName` para `Grupo Space Escape`.
- [ ] **Step 3:** Escrever `TesteProjeto.ProjetoUsaInputSystem()`, que verifica por reflexão: `UnityEditor.PlayerSettings` tem a propriedade interna `activeInputHandler`, com valor 1. Se isso não for simples, verificar por texto que `ProjectSettings.asset` contém `activeInputHandler: 1`.
- [ ] **Step 4:** Rodar o comando de testes. A primeira execução importa o projeto e pode demorar. Esperado: 1 teste aprovado. Se a Unity reclamar de licença, parar e pedir ao usuário para abrir o Unity Hub logado.
- [ ] **Step 5:** Escrever `LEIA-ME.md` em português: instalar a Unity **6000.6.0f1** pelo Unity Hub, Add → pasta do projeto, abrir `Assets/Scenes/Menu`, apertar Play. Incluir os controles (WASD/setas, Espaço, Shift) e o comando para regerar as cenas, caso alguém precise.
- [ ] **Step 6:** Commit `chore: projeto base Unity 6 URP 2D`.

### Task 2: Sprites e controles gerados

**Files:**
- Create: `Assets/Editor/GeradorProjeto.cs` (só a parte de sprites e input nesta task)
- Create (gerados): `Assets/Sprites/Nave.png`, `Meteoro1.png`, `Meteoro2.png`, `Meteoro3.png`, `Tiro.png`, `Portal.png`, `FundoVerde.png`, `FundoAzul.png`, `FundoRosa.png`, `Assets/Scripts/ControlesNave.inputactions`
- Test: `Assets/Editor/Testes/TesteGerador.cs`

**Interfaces:**
- Produces: `public static void GeradorProjeto.GerarTudo()` (por enquanto chama `GerarSprites()` e `GerarControles()`; as Tasks 6 e 7 adicionam mais chamadas), `public static void GerarSprites()`, `public static void GerarControles()`.
- Input asset `ControlesNave`, mapa `nave`, com as ações: `movimento` (Value/Vector2, composite 2D Vector com WASD + setas, modo normalizado), `atirar` (Button, `<Keyboard>/space`), `teleportar` (Button, `<Keyboard>/leftShift` e `<Keyboard>/rightShift`). Seguir o formato JSON do `MapaJogador.inputactions` do professor. Sem gerar classe C#.

- [ ] **Step 1: Testes que falham** em `TesteGerador`:
  - `SpritesForamGerados`: depois de `GerarSprites()`, cada caminho acima carrega com `AssetDatabase.LoadAssetAtPath<Sprite>` e não é null.
  - `ControlesTemAsTresAcoes`: `AssetDatabase.LoadAssetAtPath<InputActionAsset>(".../ControlesNave.inputactions").FindActionMap("nave")` tem `movimento`, `atirar` e `teleportar`, e `movimento` tem bindings para `<Keyboard>/w` e `<Keyboard>/upArrow`.
- [ ] **Step 2:** Rodar os testes. Esperado: FAIL (falha de compilação ou de assert).
- [ ] **Step 3:** Implementar. Desenhar com `Texture2D` + `SetPixel`, depois `EncodeToPNG` e `File.WriteAllBytes`. Em seguida usar `TextureImporter` com `textureType = Sprite` e `spritePixelsPerUnit = 100`, `filterMode = Point` nos objetos pequenos. Tamanhos: nave 64×64 (triângulo claro apontando para cima, cabine colorida); meteoros 64×64 (pedra cinza irregular, 3 formatos, ruído com seed fixa); tiro 8×24 (amarelo); portal 128×128 (anel branco, para a cor vir do `SpriteRenderer`); fundos 1920×1080 (gradiente escuro no tom da fase, ~300 estrelas e 2 planetas, seed fixa). Rodar de novo não pode duplicar nada.
- [ ] **Step 4:** Rodar os testes. Esperado: PASS.
- [ ] **Step 5:** Commit `feat: gerador de sprites e controles da nave`.

### Task 3: Nave

**Files:**
- Create: `Assets/Scripts/Nave.cs`
- Test: `Assets/Editor/Testes/TesteNave.cs`

**Interfaces:**
- Consumes: `GameManager.instancia.GameOver()` e `GameManager.instancia.EntrarNoPortal()` (Task 4). Sempre verificar `GameManager.instancia != null` antes de chamar.
- Produces (`public class Nave : MonoBehaviour`):
  - campos públicos: `int vidas = 3`, `float velocidade = 6`, `float intervaloTiro = 0.25f`, `float distanciaTeleporte = 3`, `float recargaTeleporte = 5`, `float tempoInvulneravel = 1.5f`, `float tempoInvulneravelTeleporte = 0.3f`, `float limiteX`, `float limiteY`, `GameObject prefabTiro`, `Rigidbody2D rig`, `SpriteRenderer sprite`
  - estado público para HUD/testes: `float contadorTeleporte` (0 = pronto), `float contadorInvulneravel`
  - `public void OnMove(InputAction.CallbackContext input)`, `public void OnAtirar(InputAction.CallbackContext input)` (`atirando = input.ReadValueAsButton()`), `public void OnTeleportar(InputAction.CallbackContext input)` (só quando `input.performed`)
  - `public Vector2 PrenderNaTela(Vector2 posicao)`, `public Vector2 DestinoTeleporte(Vector2 posicao, Vector2 direcao)`, `public bool Teleportar()` (false se estiver em recarga), `public void ReceberDano()`, `public bool EstaInvulneravel()`, `public void AtualizarContadores(float tempo)` (o `Update` chama com `Time.deltaTime`)
- `Start`: pega `Rigidbody2D` e `SpriteRenderer` e calcula `limiteX = Camera.main.orthographicSize * Camera.main.aspect - 0.4f` e `limiteY = Camera.main.orthographicSize - 0.4f` (se a câmera existir). `Update`: `rig.linearVelocity = direcao * velocidade`, prende a posição na tela, atira se `atirando` e o contador de tiro zerou (`Instantiate(prefabTiro)` um pouco acima da nave), pisca o sprite enquanto estiver invulnerável (liga e desliga `sprite.enabled`). `OnTriggerEnter2D`: tag `Meteoro` → `ReceberDano()` e `Destroy` do meteoro; tag `Finish` → `GameManager.instancia.EntrarNoPortal()`.

- [ ] **Step 1: Testes que falham** em `TesteNave` (nave criada com `new GameObject().AddComponent<Nave>()`, `limiteX = 8`, `limiteY = 4.6f`):
  - `PrenderNaTelaSegura`: `PrenderNaTela(new Vector2(20, -20)) == new Vector2(8, -4.6f)`.
  - `TeleporteVaiNaDirecao`: `DestinoTeleporte(Vector2.zero, Vector2.right) == new Vector2(3, 0)`.
  - `TeleporteParadoVaiParaCima`: `DestinoTeleporte(Vector2.zero, Vector2.zero) == new Vector2(0, 3)`.
  - `TeleporteNaBordaFicaNaTela` (Review Focus 1): `DestinoTeleporte(new Vector2(7, 0), Vector2.right) == new Vector2(8, 0)`.
  - `TeleporteTemRecarga`: primeiro `Teleportar()` é true e `contadorTeleporte == 5`; o segundo é false; depois de `AtualizarContadores(5)` volta a ser true.
  - `TeleporteDeixaInvulneravel`: depois de `Teleportar()`, `EstaInvulneravel()` é true; depois de `AtualizarContadores(0.31f)`, é false.
  - `DanoTiraUmaVida`: `ReceberDano()` deixa `vidas == 2` e `EstaInvulneravel()` true.
  - `DoisMeteorosAoMesmoTempo` (Review Focus 2): `ReceberDano(); ReceberDano();` deixa `vidas == 2`; depois de `AtualizarContadores(1.6f)` e `ReceberDano()`, `vidas == 1`.
  - `VidaNuncaNegativa`: com `vidas = 1`, `ReceberDano()` deixa 0, e outro dano depois do contador zerar continua 0.
- [ ] **Step 2:** Rodar. Esperado: FAIL.
- [ ] **Step 3:** Implementar `Nave.cs` conforme as Interfaces.
- [ ] **Step 4:** Rodar. Esperado: PASS (inclui os testes anteriores).
- [ ] **Step 5:** Commit `feat: nave com movimento, tiro, teleporte e vida`.

### Task 4: GameManager, fases e portal

**Files:**
- Create: `Assets/Scripts/Fase.cs`, `Assets/Scripts/GameManager.cs`, `Assets/Scripts/Portal.cs`
- Test: `Assets/Editor/Testes/TesteFases.cs`

**Interfaces:**
- `[System.Serializable] public class Fase { public string nome; public float tempo_portal; public float intervalo_meteoros; public float velocidade_meteoros; }`
- `public class GameManager : MonoBehaviour`, mesmo singleton do professor (`public static GameManager instancia {private set; get;}`, `Awake` com `DontDestroyOnLoad` e `Destroy` do duplicado). Campos: `public List<Fase> fases`, `public Portal portal`; a fase registra o portal dela no `Start` do `Portal`, fazendo `GameManager.instancia.portal = this`.
  - `public Fase FaseAtual()`: procura em `fases` pelo nome da cena ativa (`SceneManager.GetActiveScene().name`); se não achar, null. (Review Focus 5: não depende de um índice guardado.)
  - `public string ProximaCena(string cenaAtual)`: nome da próxima fase da lista, ou `"Vitoria"` depois da última; cena desconhecida → `"Menu"`.
  - `public void EntrarNoPortal()`: se `portal != null && portal.ativo`, carrega `ProximaCena(cena ativa)`; senão não faz nada.
  - `public void IniciarJogo()` → `LoadScene("Fase1")`; `public void GameOver()` → `"GameOver"`; `public void VoltarMenu()` → `"Menu"`; `public void SairDoJogo()` → `Application.Quit()` com `Debug.Log`, como o do professor.
  - Se `fases` estiver vazia no `Awake`, preencher com os valores das Global Constraints (assim os testes e cenas novas sempre têm as três fases).
- `public class Portal : MonoBehaviour`: `public float tempoRestante`, `public bool ativo`, `public SpriteRenderer sprite`; `Start` lê `GameManager.instancia.FaseAtual().tempo_portal` (se existir); `public void Carregar(float tempo)` desconta o tempo e, ao chegar a 0, faz `ativo = true` e muda a cor (apagado: cinza com alfa 0,35; ativo: ciano forte); `Update` chama `Carregar(Time.deltaTime)` e gira o portal devagar.

- [ ] **Step 1: Testes que falham** em `TesteFases`:
  - `ProximaCenaSegueAOrdem`: com o GameManager padrão, `ProximaCena("Fase1") == "Fase2"`, `ProximaCena("Fase2") == "Fase3"`, `ProximaCena("Fase3") == "Vitoria"`, `ProximaCena("xyz") == "Menu"`.
  - `FasesPadraoTemOsValoresDoGdd`: `fases[0..2]` com os tempos 30/40/50, os intervalos 1.2/0.9/0.6 e as velocidades 3/4.5/6.
  - `PortalComecaDesligado`: um portal com `tempoRestante = 30` fica `ativo == false` depois de `Carregar(29)` e `true` depois de mais `Carregar(1)`.
  - `PortalDesligadoNaoTeleporta` (Review Focus 3): fica para a Task 7 (precisa de cena); aqui só testar que `EntrarNoPortal()` com `portal.ativo == false` não lança exceção.
  - Limpeza: cada teste destrói os GameObjects que criou (`Object.DestroyImmediate`).
- [ ] **Step 2:** Rodar. Esperado: FAIL.
- [ ] **Step 3:** Implementar os três scripts.
- [ ] **Step 4:** Rodar. Esperado: PASS.
- [ ] **Step 5:** Commit `feat: game manager, fases e portal`.

### Task 5: Meteoros, tiros, HUD e botões

**Files:**
- Create: `Assets/Scripts/Meteoro.cs`, `Assets/Scripts/Tiro.cs`, `Assets/Scripts/GeradorMeteoros.cs`, `Assets/Scripts/Hud.cs`, `Assets/Scripts/Botoes.cs`
- Test: `Assets/Editor/Testes/TesteMeteoros.cs`

**Interfaces:**
- `Meteoro`: `public float velocidade`; o `Update` desce `transform.position` com `velocidade * Time.deltaTime` e gira devagar; abaixo de `y < -7` faz `Destroy`.
- `Tiro`: `public float velocidade = 12`; sobe; acima de `y > 7` faz `Destroy`; `OnTriggerEnter2D` com tag `Meteoro` → `Destroy` dos dois.
- `GeradorMeteoros`: `public GameObject[] prefabsMeteoro`, `public float intervalo`, `public float velocidade`, `public float limiteX = 8`; `Start` lê `intervalo_meteoros` e `velocidade_meteoros` da `FaseAtual()`; `public bool PodeGerar()` (false se `GameManager.instancia.portal` existir e estiver ativo); `public void Contar(float tempo)` (o `Update` chama com `Time.deltaTime`): quando o contador passa do `intervalo` e `PodeGerar()`, faz `Instantiate` de um prefab aleatório em `x = Random.Range(-limiteX, limiteX)`, `y = 6`, com velocidade `velocidade * Random.Range(0.8f, 1.2f)` e escala `Random.Range(0.7f, 1.3f)`.
- `Hud`: `public Text textoVidas, textoPortal, textoTeleporte, textoFase; public Nave nave; public Portal portal`. Mostra `"Vidas: 3"`; `"Portal: 23s"` ou `"PORTAL PRONTO!"`; `"Teleporte: pronto"` ou `"Teleporte: 3s"` (arredondar para cima); e o nome da fase, por exemplo `"Setor 1"`.
- `Botoes`: `public void Jogar()`, `public void Menu()`, `public void Sair()`, chamando `GameManager.instancia` (os botões de cada cena apontam para esse script da própria cena, porque o GameManager vem de outra cena com `DontDestroyOnLoad`).

- [ ] **Step 1: Testes que falham** em `TesteMeteoros`:
  - `GeradorParaQuandoPortalAtiva`: com GameManager + Portal `ativo = true`, `PodeGerar()` é false; com `ativo = false`, é true.
  - `GeradorCriaMeteoroNoIntervalo`: gerador com `intervalo = 1` e um prefab de teste; `Contar(0.5f)` não cria nada; depois de `Contar(0.6f)`, existe 1 objeto com o componente `Meteoro`, com `y == 6` e `|x| <= 8`.
  - `GeradorNaoCriaComPortalAtivo`: mesmo cenário com o portal ativo → depois de `Contar(5)`, nenhum `Meteoro`.
- [ ] **Step 2:** Rodar. Esperado: FAIL.
- [ ] **Step 3:** Implementar os cinco scripts.
- [ ] **Step 4:** Rodar. Esperado: PASS.
- [ ] **Step 5:** Commit `feat: meteoros, tiros, HUD e botoes`.

### Task 6: Gerador de prefabs e cenas

**Files:**
- Modify: `Assets/Editor/GeradorProjeto.cs` (adicionar `GerarTags()`, `GerarPrefabs()`, `GerarCenas()`, `ConfigurarBuild()` no `GerarTudo()`)
- Create (gerados): `Assets/Prefabs/Tiro.prefab`, `Meteoro1..3.prefab`, `GameManager.prefab`; `Assets/Scenes/Menu.unity`, `Fase1.unity`, `Fase2.unity`, `Fase3.unity`, `GameOver.unity`, `Vitoria.unity`
- Test: `Assets/Editor/Testes/TesteCenas.cs`

**Conteúdo (decisões):**
- Tags criadas via `SerializedObject` do `TagManager.asset`.
- Prefab Tiro: sprite `Tiro`, `BoxCollider2D` isTrigger, `Rigidbody2D` Kinematic, tag `Tiro`. Prefabs Meteoro1..3: sprite do meteoro, `CircleCollider2D` isTrigger, `Rigidbody2D` Kinematic, tag `Meteoro`. GameManager: só o componente (as fases são preenchidas pelo `Awake`, mas também deixar a lista serializada com os valores).
- Toda cena tem: Main Camera ortográfica com size 5, fundo preto, `UniversalAdditionalCameraData`, `Light2D` Global (para o URP 2D não escurecer); uma instância do prefab GameManager; Canvas (Screen Space Overlay, `CanvasScaler` Scale With Screen Size 1920×1080) + EventSystem com `InputSystemUIInputModule`; um objeto `Botoes`. Fonte: `Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")`.
- Fase1/2/3: fundo (sprite FundoVerde/FundoAzul/FundoRosa, sorting order -10, escalado para cobrir a câmera); Nave em `(0, -3.5)` com tag `Player`, `Rigidbody2D` Dynamic com gravity 0 e rotação travada, `PolygonCollider2D` isTrigger, `prefabTiro` apontando para o prefab, e `PlayerInput` com `actions = ControlesNave`, `defaultActionMap = "nave"`, `notificationBehavior = InvokeUnityEvents` e `actionEvents` ligados por `UnityEventTools.AddPersistentListener` a `Nave.OnMove` / `OnAtirar` / `OnTeleportar`; Portal em `(0, 3.8)` com tag `Finish`, `CircleCollider2D` isTrigger, cor do apagado; GeradorMeteoros com os 3 prefabs; HUD (vidas no canto superior esquerdo; portal no topo ao centro; teleporte no canto superior direito; fase embaixo à esquerda), com os campos ligados.
- Menu: título "SPACE ESCAPE"; a frase "Sua nave está presa num campo de meteoros. Atravesse os portais e volte para a base!"; os controles; botões **Jogar** e **Sair**. Fundo FundoAzul.
- GameOver: "GAME OVER", "A nave foi destruída."; botões **Tentar de novo** (`Jogar`) e **Menu**. Vitoria: "VITÓRIA!", "Você atravessou todos os setores e chegou à base!"; botão **Menu**. Fundo FundoRosa.
- `ConfigurarBuild()`: `EditorBuildSettings.scenes` na ordem das Global Constraints.

- [ ] **Step 1: Testes que falham** em `TesteCenas` (abrir cada cena com `EditorSceneManager.OpenScene`):
  - `BuildTemAsSeisCenasEmOrdem`.
  - `FasesTemOsObjetos`: em Fase1/2/3 existe exatamente 1 `Nave` com tag `Player`, 1 `Portal` com tag `Finish`, 1 `GeradorMeteoros` com 3 prefabs, 1 `Hud` sem campos nulos e 1 `GameManager`.
  - `PlayerInputLigado`: o `PlayerInput` da nave tem `notificationBehavior == InvokeUnityEvents` e, para as ações `movimento`, `atirar` e `teleportar`, o evento correspondente tem `GetPersistentEventCount() == 1`, com o método `OnMove`, `OnAtirar` e `OnTeleportar` respectivamente.
  - `BotoesLigados`: cada `Button` em Menu/GameOver/Vitoria tem 1 listener persistente apontando para um método de `Botoes`.
  - `GeradorIdempotente`: rodar `GerarTudo()` duas vezes não duplica objetos nem a cena (contar a `Nave` de novo).
- [ ] **Step 2:** Rodar. Esperado: FAIL.
- [ ] **Step 3:** Implementar e rodar o comando do gerador. Esperado: log limpo.
- [ ] **Step 4:** Rodar os testes. Esperado: PASS.
- [ ] **Step 5:** Commit `feat: gerador de prefabs e cenas`, incluindo os assets gerados e os `.meta`.

### Task 7: Fluxo completo em Play Mode e entrega

**Files:**
- Test: `Assets/Editor/Testes/TesteFluxo.cs`
- Modify: `LEIA-ME.md` (se precisar)

**Interfaces:**
- Consumes: tudo acima. Os testes usam `[UnityTest]` + `yield return new EnterPlayMode()` e `ExitPlayMode`, abrindo primeiro a cena no editor e esperando 1–2 frames depois de cada `LoadScene`.

- [ ] **Step 1: Testes que falham** em `TesteFluxo`:
  - `MenuJogarAbreFase1`: abrir o Menu, chamar `Botoes.Jogar()` → a cena ativa é `Fase1` e a nave tem 3 vidas.
  - `PortalDesligadoNaoTeleporta` (Review Focus 3): na Fase1, `EntrarNoPortal()` com o portal carregando → continua na Fase1.
  - `PortalLevaAteVitoria`: na Fase1, `portal.Carregar(999)` e `EntrarNoPortal()` → Fase2; repetir → Fase3; repetir → `Vitoria`.
  - `FaseDiretaUsaValoresDela` (Review Focus 5): abrir a Fase3 direto (sem o Menu) → `portal.tempoRestante` ≈ 50 e o gerador com `intervalo == 0.6f` e `velocidade == 6`.
  - `MeteoroTiraVidaENaveMorreVaiParaGameOver`: na Fase1, chamar `ReceberDano()` 3 vezes, com `AtualizarContadores(2)` entre elas → a cena vira `GameOver`.
  - `JogarDeNovoReinicia` (Review Focus 4): no GameOver, `Botoes.Jogar()` → Fase1, `vidas == 3`, e `Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length == 1`.
  - `TiroDestroiMeteoro`: na Fase1, criar um meteoro parado em `(0, 0)` e um tiro em `(0, -1)`, esperar ~0,3 s → nenhum dos dois existe mais.
- [ ] **Step 2:** Rodar. Esperado: FAIL ou PASS. Os que já passarem confirmam as tasks anteriores; os que falharem apontam bugs reais, corrigir nos scripts.
- [ ] **Step 3:** Corrigir o necessário até tudo passar.
- [ ] **Step 4:** Verificação final: rodar o gerador e os testes completos do zero (apagar `Library/` antes não é necessário). Esperado: saída 0, `failed="0"`. Conferir que nenhum script em `Assets/Scripts` usa `IEnumerator`, `event `, `delegate`, `using System.Linq` ou `ScriptableObject` (`grep`).
- [ ] **Step 5:** Commit `test: fluxo completo do jogo`. Pedir ao usuário para abrir na Unity e jogar de verdade (sensação, dificuldade, visual), porque os testes não cobrem isso.
