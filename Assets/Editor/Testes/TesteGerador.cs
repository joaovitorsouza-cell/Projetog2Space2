using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class TesteGerador
{
    string[] sprites = {
        "Nave", "Meteoro1", "Meteoro2", "Meteoro3", "Tiro", "Portal",
        "FundoVerde", "FundoAzul", "FundoRosa"
    };

    [Test]
    public void SpritesForamGerados()
    {

        foreach (string nome in sprites)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + nome + ".png");
            Assert.IsNotNull(s, nome);
        }
    }

    [Test]
    public void ControlesTemAsTresAcoes()
    {

        InputActionAsset controles = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Scripts/ControlesNave.inputactions");
        Assert.IsNotNull(controles);
        InputActionMap mapa = controles.FindActionMap("nave");
        Assert.IsNotNull(mapa);
        InputAction movimento = mapa.FindAction("movimento");
        Assert.IsNotNull(movimento);
        Assert.IsNotNull(mapa.FindAction("atirar"));
        Assert.IsNotNull(mapa.FindAction("teleportar"));
        bool temW = false, temCima = false;
        foreach (InputBinding b in movimento.bindings)
        {
            if (b.path == "<Keyboard>/w") temW = true;
            if (b.path == "<Keyboard>/upArrow") temCima = true;
        }
        Assert.IsTrue(temW);
        Assert.IsTrue(temCima);
    }
}
