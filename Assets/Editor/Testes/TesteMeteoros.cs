using NUnit.Framework;
using UnityEngine;

public class TesteMeteoros
{
    GameObject objeto;
    GameObject prefab;
    GeradorMeteoros gerador;
    Portal portal;

    [SetUp]
    public void Preparar()
    {
        objeto = new GameObject("GeradorTeste");
        GameManager gm = objeto.AddComponent<GameManager>();
        portal = objeto.AddComponent<Portal>();
        gm.portal = portal;
        gerador = objeto.AddComponent<GeradorMeteoros>();
        gerador.gameManager = gm;
        prefab = new GameObject("MeteoroTeste");
        prefab.AddComponent<Meteoro>();
        gerador.prefabsMeteoro = new GameObject[] { prefab };
        gerador.intervalo = 1;
        gerador.velocidade = 3;
    }

    [TearDown]
    public void Limpar()
    {
        foreach (Meteoro m in Object.FindObjectsByType<Meteoro>(FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(m.gameObject);
        }
        Object.DestroyImmediate(objeto);
    }

    int ContarMeteoros()
    {
        // o prefab de teste tambem esta na cena, entao desconta ele
        return Object.FindObjectsByType<Meteoro>(FindObjectsSortMode.None).Length - 1;
    }

    [Test]
    public void GeradorParaQuandoPortalAtiva()
    {
        portal.ativo = true;
        Assert.IsFalse(gerador.PodeGerar());
        portal.ativo = false;
        Assert.IsTrue(gerador.PodeGerar());
    }

    [Test]
    public void GeradorCriaMeteoroNoIntervalo()
    {
        gerador.Contar(0.5f);
        Assert.AreEqual(0, ContarMeteoros());
        gerador.Contar(0.6f);
        Assert.AreEqual(1, ContarMeteoros());
        foreach (Meteoro m in Object.FindObjectsByType<Meteoro>(FindObjectsSortMode.None))
        {
            if (m.gameObject == prefab) continue;
            Assert.AreEqual(6f, m.transform.position.y, 0.001f);
            Assert.LessOrEqual(Mathf.Abs(m.transform.position.x), 8f);
            Assert.Greater(m.velocidade, 0f);
        }
    }

    [Test]
    public void GeradorNaoCriaComPortalAtivo()
    {
        portal.ativo = true;
        gerador.Contar(5);
        Assert.AreEqual(0, ContarMeteoros());
    }
}
