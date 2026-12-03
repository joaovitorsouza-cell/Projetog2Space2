using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia {private set; get;}

    // nome da cena, tempo do portal, intervalo dos meteoros, velocidade dos meteoros
    public List<Fase> fases = new List<Fase>()
    {
        new Fase("Fase1", 30, 1.2f, 3),
        new Fase("Fase2", 40, 0.9f, 4.5f),
        new Fase("Fase3", 50, 0.6f, 6)
    };

    // o portal da fase atual se registra aqui quando a fase comeca
    public Portal portal;

    void Awake()
    {
        if(instancia != null && instancia != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // procura a fase pelo nome da cena que esta aberta
    public Fase FaseAtual()
    {
        string cena = SceneManager.GetActiveScene().name;
        foreach (Fase fase in fases)
        {
            if (fase.nome == cena)
            {
                return fase;
            }
        }
        return null;
    }

    public string ProximaCena(string cenaAtual)
    {
        for (int i = 0; i < fases.Count; i++)
        {
            if (fases[i].nome == cenaAtual)
            {
                if (i + 1 < fases.Count)
                {
                    return fases[i + 1].nome;
                }
                return "Vitoria";
            }
        }
        return "Menu";
    }

    public void EntrarNoPortal()
    {
        if (portal != null && portal.ativo)
        {
            SceneManager.LoadScene(ProximaCena(SceneManager.GetActiveScene().name));
        }
    }

    public void IniciarJogo()
    {
        SceneManager.LoadScene("Fase1");
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void SairDoJogo()
    {
        Debug.Log("O jogo está sendo encerrado!");
        Application.Quit();
    }
}
