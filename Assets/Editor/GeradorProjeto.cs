using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Gera automaticamente as imagens, os controles, os prefabs e as cenas do jogo.
// Pode ser rodado pelo menu "Space Escape > Gerar Projeto" ou em batchmode:
// Unity.exe -batchmode -quit -projectPath <pasta> -executeMethod GeradorProjeto.GerarTudo
public static class GeradorProjeto
{
    const string pastaSprites = "Assets/Sprites";
    const string caminhoControles = "Assets/Scripts/ControlesNave.inputactions";

    [MenuItem("Space Escape/Gerar Projeto")]
    static void GerarPeloMenu()
    {
        bool confirmar = EditorUtility.DisplayDialog("Gerar Projeto",
            "Isso vai APAGAR e recriar todas as cenas, prefabs e imagens (Assets/Scenes, Assets/Prefabs, Assets/Sprites). " +
            "Qualquer mudança feita nelas será perdida. Continuar?", "Recriar tudo", "Cancelar");
        if (confirmar)
        {
            GerarTudo();
        }
    }

    public static void GerarTudo()
    {
        GerarSprites();
        GerarControles();
        GerarTags();
        GerarPrefabs();
        GerarCenas();
        ConfigurarBuild();
        AssetDatabase.SaveAssets();
        Debug.Log("GeradorProjeto: tudo gerado.");
    }

    // ---------------------------------------------------------------- sprites

    public static void GerarSprites()
    {
        Directory.CreateDirectory(pastaSprites);
        SalvarSprite("Nave", DesenharNave(), true);
        SalvarSprite("Meteoro1", DesenharMeteoro(11), true);
        SalvarSprite("Meteoro2", DesenharMeteoro(22), true);
        SalvarSprite("Meteoro3", DesenharMeteoro(33), true);
        SalvarSprite("Tiro", DesenharTiro(), true);
        SalvarSprite("Portal", DesenharPortal(), false);
        SalvarSprite("FundoVerde", DesenharFundo(new Color(0.02f, 0.16f, 0.07f), new Color(0.3f, 0.9f, 0.4f), 1), false);
        SalvarSprite("FundoAzul", DesenharFundo(new Color(0.02f, 0.06f, 0.2f), new Color(0.3f, 0.55f, 1f), 2), false);
        SalvarSprite("FundoRosa", DesenharFundo(new Color(0.18f, 0.02f, 0.14f), new Color(1f, 0.4f, 0.8f), 3), false);
    }

    static void SalvarSprite(string nome, Texture2D textura, bool pequeno)
    {
        string caminho = pastaSprites + "/" + nome + ".png";
        File.WriteAllBytes(caminho, textura.EncodeToPNG());
        Object.DestroyImmediate(textura);
        AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceUpdate);

        TextureImporter importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Single;
        importador.spritePixelsPerUnit = 100;
        importador.alphaIsTransparency = true;
        importador.mipmapEnabled = false;
        importador.filterMode = pequeno ? FilterMode.Point : FilterMode.Bilinear;
        importador.textureCompression = TextureImporterCompression.Uncompressed;
        importador.maxTextureSize = 2048;
        importador.SaveAndReimport();
    }

    static Texture2D NovaTextura(int largura, int altura, Color32[] pixels)
    {
        Texture2D textura = new Texture2D(largura, altura, TextureFormat.RGBA32, false);
        textura.SetPixels32(pixels);
        textura.Apply();
        return textura;
    }

    static Texture2D DesenharNave()
    {
        int t = 64;
        Color32[] p = new Color32[t * t];
        for (int y = 0; y < t; y++)
        {
            for (int x = 0; x < t; x++)
            {
                Color cor = Color.clear;
                float meia = 28f * (1f - (y - 6) / 56f);
                float dx = Mathf.Abs(x - 31.5f);
                if (y >= 6 && y <= 62 && dx <= meia)
                {
                    float borda = meia - dx;
                    cor = borda < 2.5f ? new Color(0.45f, 0.5f, 0.6f) : new Color(0.85f, 0.88f, 0.95f);
                    if (y < 12 && dx > meia - 8) cor = new Color(0.9f, 0.25f, 0.25f);
                }
                if (Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 30)) < 6) cor = new Color(0.2f, 0.8f, 1f);
                if (y < 6 && dx < 5) cor = new Color(1f, 0.6f, 0.1f, 1f - y / 8f);
                p[y * t + x] = cor;
            }
        }
        return NovaTextura(t, t, p);
    }

    static Texture2D DesenharMeteoro(int semente)
    {
        int t = 64;
        System.Random aleatorio = new System.Random(semente);
        float[] fase = new float[3];
        float[] forca = new float[3];
        for (int i = 0; i < 3; i++)
        {
            fase[i] = (float)aleatorio.NextDouble() * 6.28f;
            forca[i] = 2f + (float)aleatorio.NextDouble() * 3f;
        }
        Vector2[] crateras = new Vector2[3];
        for (int i = 0; i < 3; i++)
            crateras[i] = new Vector2(18 + aleatorio.Next(28), 18 + aleatorio.Next(28));

        Color32[] p = new Color32[t * t];
        for (int y = 0; y < t; y++)
        {
            for (int x = 0; x < t; x++)
            {
                float dx = x - 31.5f, dy = y - 31.5f;
                float angulo = Mathf.Atan2(dy, dx);
                float raio = 23f;
                for (int i = 0; i < 3; i++) raio += Mathf.Sin(angulo * (i + 2) + fase[i]) * forca[i];
                float distancia = Mathf.Sqrt(dx * dx + dy * dy);
                Color cor = Color.clear;
                if (distancia < raio)
                {
                    float luz = 0.45f + 0.25f * ((dx * -0.5f + dy * 0.7f) / raio);
                    if (raio - distancia < 2.5f) luz -= 0.15f;
                    foreach (Vector2 c in crateras)
                        if (Vector2.Distance(new Vector2(x, y), c) < 4.5f) luz -= 0.12f;
                    cor = new Color(luz, luz * 0.95f, luz * 0.9f);
                }
                p[y * t + x] = cor;
            }
        }
        return NovaTextura(t, t, p);
    }

    static Texture2D DesenharTiro()
    {
        int largura = 8, altura = 24;
        Color32[] p = new Color32[largura * altura];
        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
            {
                float dx = Mathf.Abs(x - 3.5f);
                Color cor = Color.clear;
                if (dx < 3.5f) cor = new Color(1f, 0.85f, 0.2f);
                if (dx < 1.5f) cor = new Color(1f, 1f, 0.8f);
                if (y < 3 || y > altura - 3) cor.a *= 0.5f;
                p[y * largura + x] = cor;
            }
        }
        return NovaTextura(largura, altura, p);
    }

    static Texture2D DesenharPortal()
    {
        int t = 128;
        Color32[] p = new Color32[t * t];
        for (int y = 0; y < t; y++)
        {
            for (int x = 0; x < t; x++)
            {
                float dx = x - 63.5f, dy = y - 63.5f;
                float distancia = Mathf.Sqrt(dx * dx + dy * dy);
                float angulo = Mathf.Atan2(dy, dx);
                float alfa = 0;
                if (distancia > 44 && distancia < 60)
                    alfa = 1f - Mathf.Abs(distancia - 52) / 8f;
                else if (distancia <= 44)
                    alfa = 0.25f + 0.15f * Mathf.Sin(angulo * 3 + distancia * 0.25f);
                p[y * t + x] = new Color(1, 1, 1, Mathf.Clamp01(alfa));
            }
        }
        return NovaTextura(t, t, p);
    }

    static Texture2D DesenharFundo(Color tom, Color corPlaneta, int semente)
    {
        int largura = 1920, altura = 1080;
        System.Random aleatorio = new System.Random(semente);
        Color32[] p = new Color32[largura * altura];
        for (int y = 0; y < altura; y++)
        {
            Color linha = Color.Lerp(Color.black, tom, (float)y / altura);
            for (int x = 0; x < largura; x++) p[y * largura + x] = linha;
        }

        for (int i = 0; i < 2; i++)
        {
            int cx = 200 + aleatorio.Next(largura - 400);
            int cy = 200 + aleatorio.Next(altura - 400);
            int r = 40 + aleatorio.Next(80);
            Color cor = Color.Lerp(corPlaneta, Color.white, i * 0.3f) * 0.6f;
            for (int y = cy - r; y <= cy + r; y++)
            {
                for (int x = cx - r; x <= cx + r; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    if (dx * dx + dy * dy > r * r) continue;
                    float luz = 0.5f + 0.5f * ((-dx + dy) / (r * 1.5f));
                    Color c = cor * Mathf.Clamp(luz, 0.2f, 1f);
                    c.a = 1;
                    p[y * largura + x] = c;
                }
            }
        }

        for (int i = 0; i < 300; i++)
        {
            int x = aleatorio.Next(largura - 2), y = aleatorio.Next(altura - 2);
            byte brilho = (byte)(140 + aleatorio.Next(115));
            Color32 estrela = new Color32(brilho, brilho, brilho, 255);
            p[y * largura + x] = estrela;
            if (aleatorio.Next(5) == 0)
            {
                p[y * largura + x + 1] = estrela;
                p[(y + 1) * largura + x] = estrela;
                p[(y + 1) * largura + x + 1] = estrela;
            }
        }
        return NovaTextura(largura, altura, p);
    }

    // -------------------------------------------------------------- controles

    public static void GerarControles()
    {
        Directory.CreateDirectory("Assets/Scripts");
        string json = @"{
    ""version"": 1,
    ""name"": ""ControlesNave"",
    ""maps"": [
        {
            ""name"": ""nave"",
            ""id"": ""3f1d6c1e-0a01-4b6a-9a10-000000000001"",
            ""actions"": [
                { ""name"": ""movimento"", ""type"": ""Value"", ""id"": ""3f1d6c1e-0a01-4b6a-9a10-000000000002"", ""expectedControlType"": ""Vector2"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": true },
                { ""name"": ""atirar"", ""type"": ""Button"", ""id"": ""3f1d6c1e-0a01-4b6a-9a10-000000000003"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false },
                { ""name"": ""teleportar"", ""type"": ""Button"", ""id"": ""3f1d6c1e-0a01-4b6a-9a10-000000000004"", ""expectedControlType"": ""Button"", ""processors"": """", ""interactions"": """", ""initialStateCheck"": false }
            ],
            ""bindings"": [
" + Composto("WASD", "w", "s", "a", "d", 10) + @",
" + Composto("Setas", "upArrow", "downArrow", "leftArrow", "rightArrow", 20) + @",
" + Ligacao("<Keyboard>/space", "atirar", 30) + @",
" + Ligacao("<Keyboard>/leftShift", "teleportar", 31) + @",
" + Ligacao("<Keyboard>/rightShift", "teleportar", 32) + @"
            ]
        }
    ],
    ""controlSchemes"": []
}";
        File.WriteAllText(caminhoControles, json);
        AssetDatabase.ImportAsset(caminhoControles, ImportAssetOptions.ForceUpdate);
    }

    static string Id(int numero)
    {
        return "3f1d6c1e-0a01-4b6a-9a10-" + numero.ToString("000000000000");
    }

    static string Ligacao(string caminho, string acao, int numero)
    {
        return "                { \"name\": \"\", \"id\": \"" + Id(numero) + "\", \"path\": \"" + caminho +
               "\", \"interactions\": \"\", \"processors\": \"\", \"groups\": \"\", \"action\": \"" + acao +
               "\", \"isComposite\": false, \"isPartOfComposite\": false }";
    }

    static string Composto(string nome, string cima, string baixo, string esquerda, string direita, int numero)
    {
        string inicio = "                { \"name\": \"" + nome + "\", \"id\": \"" + Id(numero) +
                        "\", \"path\": \"2DVector\", \"interactions\": \"\", \"processors\": \"\", \"groups\": \"\", \"action\": \"movimento\", \"isComposite\": true, \"isPartOfComposite\": false }";
        string[] partes = { "up", "down", "left", "right" };
        string[] teclas = { cima, baixo, esquerda, direita };
        for (int i = 0; i < 4; i++)
        {
            inicio += ",\n                { \"name\": \"" + partes[i] + "\", \"id\": \"" + Id(numero + i + 1) +
                      "\", \"path\": \"<Keyboard>/" + teclas[i] +
                      "\", \"interactions\": \"\", \"processors\": \"\", \"groups\": \"\", \"action\": \"movimento\", \"isComposite\": false, \"isPartOfComposite\": true }";
        }
        return inicio;
    }

    // ------------------------------------------------------------ tags e prefabs

    const string pastaPrefabs = "Assets/Prefabs";
    const string pastaCenas = "Assets/Scenes";
    static readonly string[] nomesCenas = { "Menu", "Fase1", "Fase2", "Fase3", "GameOver", "Vitoria" };

    public static void GerarTags()
    {
        SerializedObject gerenciador = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = gerenciador.FindProperty("tags");
        foreach (string tag in new string[] { "Meteoro", "Tiro" })
        {
            bool existe = false;
            for (int i = 0; i < tags.arraySize; i++)
                if (tags.GetArrayElementAtIndex(i).stringValue == tag) existe = true;
            if (!existe)
            {
                tags.InsertArrayElementAtIndex(tags.arraySize);
                tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            }
        }
        gerenciador.ApplyModifiedProperties();
    }

    static Sprite CarregarSprite(string nome)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(pastaSprites + "/" + nome + ".png");
    }

    static GameObject SalvarPrefab(GameObject objeto, string nome)
    {
        string caminho = pastaPrefabs + "/" + nome + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(objeto, caminho);
        Object.DestroyImmediate(objeto);
        return prefab;
    }

    public static void GerarPrefabs()
    {
        Directory.CreateDirectory(pastaPrefabs);

        // tiro: corpo Dynamic sem gravidade para o trigger com os meteoros (Kinematic) funcionar
        GameObject tiro = new GameObject("Tiro");
        tiro.tag = "Tiro";
        tiro.AddComponent<SpriteRenderer>().sprite = CarregarSprite("Tiro");
        tiro.GetComponent<SpriteRenderer>().sortingOrder = 4;
        tiro.AddComponent<BoxCollider2D>().isTrigger = true;
        Rigidbody2D corpoTiro = tiro.AddComponent<Rigidbody2D>();
        corpoTiro.gravityScale = 0;
        corpoTiro.freezeRotation = true;
        tiro.AddComponent<Tiro>();
        SalvarPrefab(tiro, "Tiro");

        for (int i = 1; i <= 3; i++)
        {
            GameObject meteoro = new GameObject("Meteoro" + i);
            meteoro.tag = "Meteoro";
            meteoro.AddComponent<SpriteRenderer>().sprite = CarregarSprite("Meteoro" + i);
            meteoro.GetComponent<SpriteRenderer>().sortingOrder = 3;
            meteoro.AddComponent<CircleCollider2D>().isTrigger = true;
            meteoro.GetComponent<CircleCollider2D>().radius = 0.24f;
            meteoro.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            meteoro.AddComponent<Meteoro>();
            SalvarPrefab(meteoro, "Meteoro" + i);
        }

        GameObject gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();
        SalvarPrefab(gm, "GameManager");
    }

    static GameObject Prefab(string nome)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(pastaPrefabs + "/" + nome + ".prefab");
    }

    // ------------------------------------------------------------------- cenas

    public static void GerarCenas()
    {
        Directory.CreateDirectory(pastaCenas);
        GerarMenu();
        GerarFase("Fase1", "FundoVerde", "Setor 1 - Verde");
        GerarFase("Fase2", "FundoAzul", "Setor 2 - Azul");
        GerarFase("Fase3", "FundoRosa", "Setor 3 - Rosa");
        GerarGameOver();
        GerarVitoria();
    }

    public static void ConfigurarBuild()
    {
        EditorBuildSettingsScene[] lista = new EditorBuildSettingsScene[nomesCenas.Length];
        for (int i = 0; i < nomesCenas.Length; i++)
            lista[i] = new EditorBuildSettingsScene(pastaCenas + "/" + nomesCenas[i] + ".unity", true);
        EditorBuildSettings.scenes = lista;
    }

    static Scene NovaCena(string fundo)
    {
        Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camera = new GameObject("Main Camera");
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        Camera cam = camera.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camera.AddComponent<UniversalAdditionalCameraData>();

        GameObject luz = new GameObject("Luz Global");
        Light2D luz2d = luz.AddComponent<Light2D>();
        luz2d.lightType = Light2D.LightType.Global;
        luz2d.intensity = 1;

        GameObject imagemFundo = new GameObject("Fundo");
        SpriteRenderer sr = imagemFundo.AddComponent<SpriteRenderer>();
        sr.sprite = CarregarSprite(fundo);
        sr.sortingOrder = -10;
        imagemFundo.transform.localScale = new Vector3(1.25f, 1.25f, 1);

        PrefabUtility.InstantiatePrefab(Prefab("GameManager"));

        GameObject eventos = new GameObject("EventSystem");
        eventos.AddComponent<EventSystem>();
        eventos.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        return cena;
    }

    static void SalvarCena(Scene cena, string nome)
    {
        EditorSceneManager.SaveScene(cena, pastaCenas + "/" + nome + ".unity");
    }

    static GameObject NovoCanvas()
    {
        GameObject canvas = new GameObject("Canvas");
        canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escala = canvas.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = 0.5f;
        canvas.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    static Text NovoTexto(GameObject pai, string nome, string conteudo, int tamanho, Vector2 ancora, Vector2 posicao, Vector2 area, TextAnchor alinhamento, Color cor)
    {
        GameObject objeto = new GameObject(nome);
        objeto.transform.SetParent(pai.transform, false);
        Text texto = objeto.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = conteudo;
        texto.fontSize = tamanho;
        texto.alignment = alinhamento;
        texto.color = cor;
        RectTransform rt = objeto.GetComponent<RectTransform>();
        rt.anchorMin = ancora;
        rt.anchorMax = ancora;
        rt.pivot = ancora;
        rt.anchoredPosition = posicao;
        rt.sizeDelta = area;
        return texto;
    }

    static void NovoBotao(GameObject pai, string rotulo, Vector2 posicao, UnityAction acao)
    {
        GameObject objeto = new GameObject("Botao " + rotulo);
        objeto.transform.SetParent(pai.transform, false);
        Image imagem = objeto.AddComponent<Image>();
        imagem.color = new Color(0.15f, 0.2f, 0.35f, 0.9f);
        Button botao = objeto.AddComponent<Button>();
        ColorBlock cores = botao.colors;
        cores.highlightedColor = new Color(0.6f, 0.8f, 1f);
        botao.colors = cores;
        UnityEventTools.AddPersistentListener(botao.onClick, acao);
        RectTransform rt = objeto.GetComponent<RectTransform>();
        rt.anchoredPosition = posicao;
        rt.sizeDelta = new Vector2(360, 80);
        NovoTexto(objeto, "Texto", rotulo, 36, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 80), TextAnchor.MiddleCenter, Color.white);
    }

    static Botoes NovosBotoes()
    {
        return new GameObject("Botoes").AddComponent<Botoes>();
    }

    static readonly Vector2 centro = new Vector2(0.5f, 0.5f);

    static void GerarMenu()
    {
        Scene cena = NovaCena("FundoAzul");
        Botoes botoes = NovosBotoes();
        GameObject canvas = NovoCanvas();
        NovoTexto(canvas, "Titulo", "SPACE ESCAPE", 110, centro, new Vector2(0, 300), new Vector2(1400, 160), TextAnchor.MiddleCenter, new Color(0.6f, 0.9f, 1f));
        NovoTexto(canvas, "Historia", "Sua nave está presa num campo de meteoros. Atravesse os portais e volte para a base!", 34, centro, new Vector2(0, 170), new Vector2(1400, 100), TextAnchor.MiddleCenter, Color.white);
        NovoTexto(canvas, "Controles", "WASD ou setas: mover    Espaço: atirar    Shift: teleporte", 28, centro, new Vector2(0, 90), new Vector2(1400, 60), TextAnchor.MiddleCenter, new Color(0.8f, 0.8f, 0.8f));
        NovoBotao(canvas, "Jogar", new Vector2(0, -60), botoes.Jogar);
        NovoBotao(canvas, "Sair", new Vector2(0, -170), botoes.Sair);
        SalvarCena(cena, "Menu");
    }

    static void GerarGameOver()
    {
        Scene cena = NovaCena("FundoRosa");
        Botoes botoes = NovosBotoes();
        GameObject canvas = NovoCanvas();
        NovoTexto(canvas, "Titulo", "GAME OVER", 110, centro, new Vector2(0, 250), new Vector2(1400, 160), TextAnchor.MiddleCenter, new Color(1f, 0.35f, 0.35f));
        NovoTexto(canvas, "Mensagem", "A nave foi destruída.", 40, centro, new Vector2(0, 120), new Vector2(1400, 80), TextAnchor.MiddleCenter, Color.white);
        NovoBotao(canvas, "Tentar de novo", new Vector2(0, -40), botoes.Jogar);
        NovoBotao(canvas, "Menu", new Vector2(0, -150), botoes.Menu);
        SalvarCena(cena, "GameOver");
    }

    static void GerarVitoria()
    {
        Scene cena = NovaCena("FundoRosa");
        Botoes botoes = NovosBotoes();
        GameObject canvas = NovoCanvas();
        NovoTexto(canvas, "Titulo", "VITÓRIA!", 110, centro, new Vector2(0, 250), new Vector2(1400, 160), TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.3f));
        NovoTexto(canvas, "Mensagem", "Você atravessou todos os setores e chegou à base!", 40, centro, new Vector2(0, 120), new Vector2(1400, 80), TextAnchor.MiddleCenter, Color.white);
        NovoBotao(canvas, "Menu", new Vector2(0, -60), botoes.Menu);
        SalvarCena(cena, "Vitoria");
    }

    static void GerarFase(string nome, string fundo, string nomeSetor)
    {
        Scene cena = NovaCena(fundo);

        // nave
        GameObject objetoNave = new GameObject("Nave");
        objetoNave.tag = "Player";
        objetoNave.transform.position = new Vector3(0, -3.5f, 0);
        SpriteRenderer spriteNave = objetoNave.AddComponent<SpriteRenderer>();
        spriteNave.sprite = CarregarSprite("Nave");
        spriteNave.sortingOrder = 5;
        Rigidbody2D corpo = objetoNave.AddComponent<Rigidbody2D>();
        corpo.gravityScale = 0;
        corpo.freezeRotation = true;
        objetoNave.AddComponent<PolygonCollider2D>().isTrigger = true;
        Nave nave = objetoNave.AddComponent<Nave>();
        nave.prefabTiro = Prefab("Tiro");
        LigarControles(objetoNave, nave);

        // portal
        GameObject objetoPortal = new GameObject("Portal");
        objetoPortal.tag = "Finish";
        objetoPortal.transform.position = new Vector3(0, 3.8f, 0);
        SpriteRenderer spritePortal = objetoPortal.AddComponent<SpriteRenderer>();
        spritePortal.sprite = CarregarSprite("Portal");
        spritePortal.sortingOrder = 1;
        objetoPortal.AddComponent<CircleCollider2D>().isTrigger = true;
        objetoPortal.GetComponent<CircleCollider2D>().radius = 0.5f;
        Portal portal = objetoPortal.AddComponent<Portal>();
        spritePortal.color = portal.corDesligado;

        // gerador de meteoros
        GeradorMeteoros gerador = new GameObject("GeradorMeteoros").AddComponent<GeradorMeteoros>();
        gerador.prefabsMeteoro = new GameObject[] { Prefab("Meteoro1"), Prefab("Meteoro2"), Prefab("Meteoro3") };

        // HUD
        GameObject canvas = NovoCanvas();
        Hud hud = canvas.AddComponent<Hud>();
        hud.nave = nave;
        hud.portal = portal;
        hud.nomeFase = nomeSetor;
        hud.textoVidas = NovoTexto(canvas, "Vidas", "Vidas: 3", 40, new Vector2(0, 1), new Vector2(30, -20), new Vector2(500, 60), TextAnchor.UpperLeft, Color.white);
        hud.textoPortal = NovoTexto(canvas, "Portal", "Portal", 40, new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(600, 60), TextAnchor.UpperCenter, new Color(0.5f, 1f, 1f));
        hud.textoTeleporte = NovoTexto(canvas, "Teleporte", "Teleporte: pronto", 40, new Vector2(1, 1), new Vector2(-30, -20), new Vector2(500, 60), TextAnchor.UpperRight, Color.white);
        hud.textoFase = NovoTexto(canvas, "Fase", nomeSetor, 32, new Vector2(0, 0), new Vector2(30, 20), new Vector2(600, 50), TextAnchor.LowerLeft, new Color(0.8f, 0.8f, 0.8f));

        NovosBotoes();
        SalvarCena(cena, nome);
    }

    // liga as acoes do Input System nos metodos da nave (como fariamos pelo Inspector)
    static void LigarControles(GameObject objetoNave, Nave nave)
    {
        InputActionAsset controles = AssetDatabase.LoadAssetAtPath<InputActionAsset>(caminhoControles);
        PlayerInput entrada = objetoNave.AddComponent<PlayerInput>();
        entrada.actions = controles;
        entrada.defaultActionMap = "nave";
        entrada.notificationBehavior = PlayerNotifications.InvokeUnityEvents;

        InputActionMap mapa = controles.FindActionMap("nave");
        PlayerInput.ActionEvent[] eventos = new PlayerInput.ActionEvent[mapa.actions.Count];
        for (int i = 0; i < mapa.actions.Count; i++)
        {
            InputAction acao = mapa.actions[i];
            PlayerInput.ActionEvent evento = new PlayerInput.ActionEvent(acao);
            if (acao.name == "movimento") UnityEventTools.AddPersistentListener(evento, nave.OnMove);
            if (acao.name == "atirar") UnityEventTools.AddPersistentListener(evento, nave.OnAtirar);
            if (acao.name == "teleportar") UnityEventTools.AddPersistentListener(evento, nave.OnTeleportar);
            eventos[i] = evento;
        }
        entrada.actionEvents = eventos;
    }
}
