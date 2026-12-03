using NUnit.Framework;
using UnityEngine;

public class TesteFases
{
    GameObject objeto;
    GameManager gm;

    [SetUp]
    public void Preparar()
    {
        objeto = new GameObject("GameManagerTeste");
        gm = objeto.AddComponent<GameManager>();
    }

    [TearDown]
    public void Limpar()
    {
        Object.DestroyImmediate(objeto);
    }

    [Test]
    public void ProximaCenaSegueAOrdem()
    {
        Assert.AreEqual("Fase2", gm.ProximaCena("Fase1"));
        Assert.AreEqual("Fase3", gm.ProximaCena("Fase2"));
        Assert.AreEqual("Vitoria", gm.ProximaCena("Fase3"));
        Assert.AreEqual("Menu", gm.ProximaCena("xyz"));
    }

    [Test]
    public void FasesPadraoTemOsValoresDoGdd()
    {
        Assert.AreEqual(3, gm.fases.Count);
        float[] tempos = { 30, 40, 50 };
        float[] intervalos = { 1.2f, 0.9f, 0.6f };
        float[] velocidades = { 3, 4.5f, 6 };
        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual("Fase" + (i + 1), gm.fases[i].nome);
            Assert.AreEqual(tempos[i], gm.fases[i].tempo_portal, 0.001f);
            Assert.AreEqual(intervalos[i], gm.fases[i].intervalo_meteoros, 0.001f);
            Assert.AreEqual(velocidades[i], gm.fases[i].velocidade_meteoros, 0.001f);
        }
    }

    [Test]
    public void PortalComecaDesligado()
    {
        Portal portal = objeto.AddComponent<Portal>();
        portal.tempoRestante = 30;
        portal.Carregar(29);
        Assert.IsFalse(portal.ativo);
        portal.Carregar(1);
        Assert.IsTrue(portal.ativo);
    }

    [Test]
    public void PortalDesligadoNaoDaErro()
    {
        Portal portal = objeto.AddComponent<Portal>();
        portal.tempoRestante = 30;
        gm.portal = portal;
        Assert.DoesNotThrow(() => gm.EntrarNoPortal());
    }
}
