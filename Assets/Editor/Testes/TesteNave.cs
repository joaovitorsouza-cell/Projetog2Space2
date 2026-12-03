using NUnit.Framework;
using UnityEngine;

public class TesteNave
{
    GameObject objeto;
    Nave nave;

    [SetUp]
    public void Preparar()
    {
        objeto = new GameObject("NaveTeste");
        nave = objeto.AddComponent<Nave>();
        nave.limiteX = 8;
        nave.limiteY = 4.6f;
    }

    [TearDown]
    public void Limpar()
    {
        Object.DestroyImmediate(objeto);
    }

    [Test]
    public void PrenderNaTelaSegura()
    {
        Assert.AreEqual(new Vector2(8, -4.6f), nave.PrenderNaTela(new Vector2(20, -20)));
    }

    [Test]
    public void TeleporteVaiNaDirecao()
    {
        Assert.AreEqual(new Vector2(3, 0), nave.DestinoTeleporte(Vector2.zero, Vector2.right));
    }

    [Test]
    public void TeleporteParadoVaiParaCima()
    {
        Assert.AreEqual(new Vector2(0, 3), nave.DestinoTeleporte(Vector2.zero, Vector2.zero));
    }

    [Test]
    public void TeleporteNaBordaFicaNaTela()
    {
        Assert.AreEqual(new Vector2(8, 0), nave.DestinoTeleporte(new Vector2(7, 0), Vector2.right));
    }

    [Test]
    public void TeleporteTemRecarga()
    {
        Assert.IsTrue(nave.Teleportar());
        Assert.AreEqual(5f, nave.contadorTeleporte);
        Assert.IsFalse(nave.Teleportar());
        nave.AtualizarContadores(5);
        Assert.IsTrue(nave.Teleportar());
    }

    [Test]
    public void TeleporteDeixaInvulneravel()
    {
        nave.Teleportar();
        Assert.IsTrue(nave.EstaInvulneravel());
        nave.AtualizarContadores(0.31f);
        Assert.IsFalse(nave.EstaInvulneravel());
    }

    [Test]
    public void DanoTiraUmaVida()
    {
        nave.ReceberDano();
        Assert.AreEqual(2, nave.vidas);
        Assert.IsTrue(nave.EstaInvulneravel());
    }

    [Test]
    public void DoisMeteorosAoMesmoTempo()
    {
        nave.ReceberDano();
        nave.ReceberDano();
        Assert.AreEqual(2, nave.vidas);
        nave.AtualizarContadores(1.6f);
        nave.ReceberDano();
        Assert.AreEqual(1, nave.vidas);
    }

    [Test]
    public void VidaNuncaNegativa()
    {
        nave.vidas = 1;
        nave.ReceberDano();
        Assert.AreEqual(0, nave.vidas);
        nave.AtualizarContadores(2);
        nave.ReceberDano();
        Assert.AreEqual(0, nave.vidas);
    }
}
