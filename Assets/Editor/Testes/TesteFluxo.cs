using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class TesteFluxo
{
    // EnterPlayMode precisa ser chamado direto no teste, por isso aqui so abrimos a cena
    static void Abrir(string cena)
    {
        EditorSceneManager.OpenScene("Assets/Scenes/" + cena + ".unity", OpenSceneMode.Single);
    }

    static IEnumerator Esperar()
    {
        yield return null;
        yield return null;
        yield return null;
    }

    // em batchmode um frame pode durar muito; aqui cada frame vale 1/60 s, como no jogo rodando normal
    static IEnumerator Frames(int quantidade)
    {
        Time.captureDeltaTime = 1f / 60;
        for (int i = 0; i < quantidade; i++)
        {
            yield return null;
        }
        Time.captureDeltaTime = 0;
    }

    static T Achar<T>() where T : Object
    {
        return Object.FindFirstObjectByType<T>();
    }

    static string CenaAtiva()
    {
        return SceneManager.GetActiveScene().name;
    }

    [UnityTest]
    public IEnumerator MenuJogarAbreFase1()
    {
        Abrir("Menu");
        yield return new EnterPlayMode();
        yield return Esperar();
        Achar<Botoes>().Jogar();
        yield return Esperar();
        Assert.AreEqual("Fase1", CenaAtiva());
        Assert.AreEqual(3, Achar<Nave>().vidas);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PortalDesligadoNaoTeleporta()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        Assert.IsFalse(Achar<Portal>().ativo);
        GameManager.instancia.EntrarNoPortal();
        yield return Esperar();
        Assert.AreEqual("Fase1", CenaAtiva());
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PortalLevaAteVitoria()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        string[] seguintes = { "Fase2", "Fase3", "Vitoria" };
        foreach (string proxima in seguintes)
        {
            Achar<Portal>().Carregar(999);
            GameManager.instancia.EntrarNoPortal();
            yield return Esperar();
            Assert.AreEqual(proxima, CenaAtiva());
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator FaseDiretaUsaValoresDela()
    {
        Abrir("Fase3");
        yield return new EnterPlayMode();
        yield return Esperar();
        Assert.AreEqual(50f, Achar<Portal>().tempoRestante, 1f);
        GeradorMeteoros gerador = Achar<GeradorMeteoros>();
        Assert.AreEqual(0.6f, gerador.intervalo, 0.001f);
        Assert.AreEqual(6f, gerador.velocidade, 0.001f);
        Assert.AreEqual(Camera.main.orthographicSize * Camera.main.aspect, gerador.limiteX, 0.01f);
        yield return new ExitPlayMode();
    }

    static void Morrer()
    {
        Nave nave = Achar<Nave>();
        for (int i = 0; i < 3; i++)
        {
            nave.ReceberDano();
            nave.AtualizarContadores(2);
        }
    }

    [UnityTest]
    public IEnumerator NaveMorreVaiParaGameOver()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        Morrer();
        yield return Esperar();
        Assert.AreEqual("GameOver", CenaAtiva());
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator JogarDeNovoReinicia()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        Morrer();
        yield return Esperar();
        Achar<Botoes>().Jogar();
        yield return Esperar();
        Assert.AreEqual("Fase1", CenaAtiva());
        Assert.AreEqual(3, Achar<Nave>().vidas);
        Assert.AreEqual(1, Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator TiroDestroiMeteoro()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        GameObject meteoro = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Meteoro1.prefab"), Vector3.zero, Quaternion.identity);
        meteoro.GetComponent<Meteoro>().velocidade = 0;
        GameObject tiro = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Tiro.prefab"), new Vector3(0, -1, 0), Quaternion.identity);
        yield return Frames(20);
        Assert.IsTrue(meteoro == null, "meteoro continua existindo");
        Assert.IsTrue(tiro == null, "tiro continua existindo");
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator MeteoroTiraVidaDaNave()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        Nave nave = Achar<Nave>();
        GameObject meteoro = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Meteoro1.prefab"), nave.transform.position + new Vector3(0, 1.5f, 0), Quaternion.identity);
        meteoro.GetComponent<Meteoro>().velocidade = 10;
        yield return Frames(25);
        Assert.AreEqual(2, nave.vidas);
        Assert.IsTrue(meteoro == null);
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator NaveParadaNoPortalEntraQuandoAtiva()
    {
        Abrir("Fase1");
        yield return new EnterPlayMode();
        yield return Esperar();
        Portal portal = Achar<Portal>();
        Achar<Nave>().transform.position = portal.transform.position;
        yield return Frames(10);
        Assert.AreEqual("Fase1", CenaAtiva());
        portal.Carregar(999);
        yield return Frames(10);
        Assert.AreEqual("Fase2", CenaAtiva());
        yield return new ExitPlayMode();
    }
}
