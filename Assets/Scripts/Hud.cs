using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    public Text textoVidas;
    public Text textoPortal;
    public Text textoTeleporte;
    public Text textoFase;
    public Nave nave;
    public Portal portal;
    public string nomeFase = "Setor 1";

    void Start()
    {
        textoFase.text = nomeFase;
    }

    void Update()
    {
        textoVidas.text = "Vidas: " + nave.vidas;

        if (portal.ativo)
        {
            textoPortal.text = "PORTAL PRONTO!";
        }
        else
        {
            textoPortal.text = "Portal: " + Mathf.CeilToInt(portal.tempoRestante) + "s";
        }

        if (nave.contadorTeleporte <= 0)
        {
            textoTeleporte.text = "Teleporte: pronto";
        }
        else
        {
            textoTeleporte.text = "Teleporte: " + Mathf.CeilToInt(nave.contadorTeleporte) + "s";
        }
    }
}
