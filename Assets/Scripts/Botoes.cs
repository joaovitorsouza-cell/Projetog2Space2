using UnityEngine;

// Os botoes de cada cena chamam este script, que repassa para o GameManager
// (o GameManager vem do Menu e nao pode ser ligado direto nos botoes das outras cenas).
public class Botoes : MonoBehaviour
{
    public void Jogar()
    {
        GameManager.instancia.IniciarJogo();
    }

    public void Menu()
    {
        GameManager.instancia.VoltarMenu();
    }

    public void Sair()
    {
        GameManager.instancia.SairDoJogo();
    }
}
