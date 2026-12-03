using System.IO;
using NUnit.Framework;

public class TesteProjeto
{
    [Test]
    public void ProjetoUsaInputSystem()
    {
        string texto = File.ReadAllText("ProjectSettings/ProjectSettings.asset");
        Assert.IsTrue(texto.Contains("activeInputHandler: 1"));
    }
}
