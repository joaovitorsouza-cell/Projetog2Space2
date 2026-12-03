# Space Escape — Design do projeto Unity

## Intenção

João e o grupo (Mateus, Arthur, Guilherme, João Vitor) fizeram o GDD do jogo **Space Escape** para uma atividade de faculdade/curso (tema "Teleporte e Espaço", baseada no GDD "O Aventureiro" do professor). A etapa atual pede só o GDD; o grupo quer **adiantar o jogo na Unity**.

O jogo precisa parecer feito por alunos que aprenderam o básico mostrado pelo professor no projeto de referência `https://github.com/stefanluks/O-Aventureiro-turma-sexta` (clonado em `C:\Users\joaov\recon\aventureiro`). Portanto o código deve seguir o estilo e os recursos daquele projeto, não um estilo profissional/avançado.

GDD completo: `https://docs.google.com/document/d/1dKohjH47vWp_j5pbCdNucL2oS6cKLcPN6WA1Pk33Rvw` (dá para baixar em texto com `/export?format=txt`). O resumo abaixo cobre todas as regras do GDD. O GDD também traz a história: uma nave presa num campo de meteoros atravessa setores por portais até voltar à base. O piloto é o personagem. O Menu deve mostrar o título "Space Escape" e uma frase curta dessa história, e a tela de Vitória deve dizer que a nave chegou à base.

## Entrega

Um **projeto Unity inteiro pronto** em `C:\Users\joaov\Projetos\SpaceEscape`: abrir na Unity, abrir a cena Menu, dar Play e jogar do começo ao fim. Cenas, objetos, prefabs, sprites, UI e ligações já montados (decidido pelo usuário: nada de "montem vocês").

## Regras do jogo (do GDD)

- 2D visto de cima, Desktop. Nave controlada com **WASD ou setas**, quatro direções, presa dentro da tela.
- **Espaço** atira para a frente (para cima). Pequeno intervalo entre tiros. Munição infinita. Tiro destrói meteoro.
- **Meteoros** nascem no topo e descem. Colidir com a nave: tira 1 vida e o meteoro some. Saindo da tela, somem. Fases seguintes: mais meteoros e mais rápidos.
- **Vida**: 3 pontos. Após dano, invulnerável por um curto tempo. Vida 0 → Game Over.
- **Portal**: cada fase tem um portal que começa desativado. Sobreviver um tempo definido ativa o portal; a partir daí novos meteoros param de nascer. Entrar no portal ativo → próxima fase. Na última fase, o portal leva à base → Vitória.
- **Teleporte (Shift)**: salto curto na direção do movimento; parado → para a frente (cima). Invulnerável durante o teleporte. Destino sempre dentro da tela. Recarga de 5 segundos.
- 3 fases com fundo espacial (estrelas, planetas distantes) em tons de **verde, azul e rosa**.

## Decidido com o usuário

- Unity 6, projeto 2D URP como o do professor. Instaladas na máquina: 6000.6.0f1 (professor usa 6000.3.9f1).
- Ferramentas iguais às do projeto de referência:
  - **Input System novo** com um asset de ações (`.inputactions`) e componente **Player Input** chamando métodos públicos `On...(InputAction.CallbackContext)` — como o `OnMove` do `Jogador.cs` do professor.
  - `Rigidbody2D` + `linearVelocity` para mover a nave.
  - `OnTriggerEnter2D` com **tags** (`Player`, `Finish`, etc.) para colisões.
  - `GameManager` singleton igual ao dele (`public static GameManager instancia {private set; get;}`, `Awake` com `DontDestroyOnLoad`), com uma lista `[System.Serializable]` de fases (como a classe `Fase`) e `SceneManager.LoadScene` para trocar de fase.
  - UI com o **`Text` antigo** (`UnityEngine.UI.Text`) e botões ligados a métodos públicos, como `IniciarJogo`/`SairDoJogo` dele.
  - `Instantiate`/`Destroy`, `Time.deltaTime`, `Random.Range`, `[SerializeField]`, `Vector2`.
- Código **simples e em português** (nomes de classes, métodos e variáveis), com o mesmo nível de complexidade do professor. Comentários curtos em português onde ajudam a explicar.
- **Sprites simples gerados por nós** (sem assets de terceiros): nave triangular, meteoros como pedras cinzas irregulares, portal como anel brilhante, projétil, fundo com estrelas no tom de cada fase. Devem poder ser trocados depois só substituindo as imagens, sem mexer em código.

## Calls do assistente (o usuário pode revisar)

- Versão: **6000.6.0f1**. O projeto vai rodar no PC de um amigo, que pode instalar essa mesma versão (confirmado pelo usuário). Deixar um `LEIA-ME.md` na raiz dizendo a versão exata a instalar no Unity Hub e qual cena abrir.
- Cenas: `Menu`, `Fase1` (verde), `Fase2` (azul), `Fase3` (rosa), `GameOver`, `Vitoria`. Menu com Jogar e Sair. GameOver com "Tentar de novo" (volta à Fase1) e "Menu". Vitória com mensagem de chegada à base e "Menu".
- Vida reinicia em 3 ao começar cada fase.
- Valores iniciais (expostos com `[SerializeField]`/listas para ajuste no Inspector):
  - Portal carrega em 30 s / 40 s / 50 s.
  - Meteoros: intervalo de nascimento 1,2 s / 0,9 s / 0,6 s; velocidade 3 / 4,5 / 6 (unidades/s), com pequena variação aleatória.
  - Tiro: intervalo 0,25 s.
  - Invulnerabilidade após dano: 1,5 s, com a nave piscando.
  - Teleporte: salto **instantâneo** de 3 unidades (muda `transform.position` e prende dentro da tela), recarga 5 s. Para cumprir "não recebe dano durante o teleporte", a nave fica invulnerável por 0,3 s depois do salto, reaproveitando o mesmo contador de invulnerabilidade do dano.
  - Tiro: segurar Espaço dispara continuamente, respeitando o intervalo.
- Portal fica visível desde o início, na parte de cima da tela, apagado/translúcido; acende quando ativa. Meteoros que já estão na tela continuam caindo depois da ativação.
- HUD na tela: vidas, tempo restante do portal (ou "PORTAL PRONTO!"), estado do teleporte (pronto / segundos restantes), nome da fase.
- Sem som, sem pontuação, sem salvar progresso.
- Repositório git local com `.gitignore` de Unity (sem enviar a nenhum lugar).

## Não-objetivos

- Som/música, pontuação, ranking, save, menu de opções, celular/controle, animações elaboradas, arte bonita.
- Mecânicas além das do GDD.

## Anti-objetivos (seria fracasso mesmo funcionando)

- Código avançado demais para os alunos explicarem (padrões, coroutines complexas, eventos C#, LINQ, ScriptableObjects, pooling, etc.) ou muito diferente do estilo do professor.
- Projeto que dá erro ao abrir ou ao dar Play, ou que exige montar coisas à mão no editor.
- Jogo que não dá para terminar (fases impossíveis) ou que não segue o GDD.

## Fica a critério do construtor

- Como montar cenas/prefabs/sprites sem abrir o editor manualmente (por exemplo, script de editor rodado em batchmode que gera tudo; o script gerador pode ficar numa pasta `Editor` e não precisa seguir o estilo de aluno, mas os scripts do jogo sim).
- Detalhes de layout da UI, tamanhos, cores exatas, câmera/resolução de referência.
- Como verificar: no mínimo compilar sem erros em batchmode e gerar as cenas; idealmente um build Windows ou teste em Play Mode confirmando que o fluxo Menu → Fase1 → Fase2 → Fase3 → Vitória e o Game Over funcionam.
