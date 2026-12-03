using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TesteCenas
{
    static string[] cenas = { "Menu", "Fase1", "Fase2", "Fase3", "GameOver", "Vitoria" };

    // os testes so leem as cenas ja geradas; nao regeneram nada para nao apagar mudancas feitas a mao

    static void Abrir(string cena)
    {
        EditorSceneManager.OpenScene("Assets/Scenes/" + cena + ".unity", OpenSceneMode.Single);
    }

    static T[] Achar<T>() where T : Object
    {
        return Object.FindObjectsByType<T>(FindObjectsSortMode.None);
    }

    [Test]
    public void BuildTemAsSeisCenasEmOrdem()
    {
        EditorBuildSettingsScene[] build = EditorBuildSettings.scenes;
        Assert.AreEqual(cenas.Length, build.Length);
        for (int i = 0; i < cenas.Length; i++)
        {
            Assert.AreEqual("Assets/Scenes/" + cenas[i] + ".unity", build[i].path);
            Assert.IsTrue(build[i].enabled);
        }
    }

    [Test]
    public void FasesTemOsObjetos([Values("Fase1", "Fase2", "Fase3")] string cena)
    {
        Abrir(cena);
        Nave[] naves = Achar<Nave>();
        Assert.AreEqual(1, naves.Length);
        Assert.AreEqual("Player", naves[0].tag);
        Assert.IsNotNull(naves[0].prefabTiro);
        Portal[] portais = Achar<Portal>();
        Assert.AreEqual(1, portais.Length);
        Assert.AreEqual("Finish", portais[0].tag);
        GeradorMeteoros[] geradores = Achar<GeradorMeteoros>();
        Assert.AreEqual(1, geradores.Length);
        Assert.AreEqual(3, geradores[0].prefabsMeteoro.Length);
        foreach (GameObject p in geradores[0].prefabsMeteoro)
        {
            Assert.IsNotNull(p);
            Assert.AreEqual("Meteoro", p.tag);
        }
        Hud[] huds = Achar<Hud>();
        Assert.AreEqual(1, huds.Length);
        Assert.IsNotNull(huds[0].textoVidas);
        Assert.IsNotNull(huds[0].textoPortal);
        Assert.IsNotNull(huds[0].textoTeleporte);
        Assert.IsNotNull(huds[0].textoFase);
        Assert.IsNotNull(huds[0].nave);
        Assert.IsNotNull(huds[0].portal);
        Assert.AreEqual(1, Achar<GameManager>().Length);
    }

    [Test]
    public void PlayerInputLigado()
    {
        Abrir("Fase1");
        PlayerInput entrada = Achar<Nave>()[0].GetComponent<PlayerInput>();
        Assert.IsNotNull(entrada);
        Assert.AreEqual(PlayerNotifications.InvokeUnityEvents, entrada.notificationBehavior);
        Assert.AreEqual("nave", entrada.defaultActionMap);
        string[] acoes = { "movimento", "atirar", "teleportar" };
        string[] metodos = { "OnMove", "OnAtirar", "OnTeleportar" };
        for (int i = 0; i < acoes.Length; i++)
        {
            InputAction acao = entrada.actions.FindAction(acoes[i]);
            PlayerInput.ActionEvent evento = null;
            foreach (PlayerInput.ActionEvent e in entrada.actionEvents)
            {
                if (e.actionId == acao.id.ToString()) evento = e;
            }
            Assert.IsNotNull(evento, acoes[i]);
            Assert.AreEqual(1, evento.GetPersistentEventCount(), acoes[i]);
            Assert.AreEqual(metodos[i], evento.GetPersistentMethodName(0));
        }
    }

    [Test]
    public void BotoesLigados([Values("Menu", "GameOver", "Vitoria")] string cena)
    {
        Abrir(cena);
        Button[] botoes = Achar<Button>();
        Assert.Greater(botoes.Length, 0);
        foreach (Button b in botoes)
        {
            Assert.AreEqual(1, b.onClick.GetPersistentEventCount(), b.name);
            Assert.IsInstanceOf<Botoes>(b.onClick.GetPersistentTarget(0), b.name);
        }
    }
}
