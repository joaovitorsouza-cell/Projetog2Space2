using UnityEngine;

public class Portal : MonoBehaviour
{
    public float tempoRestante = 30;
    public bool ativo = false;
    public SpriteRenderer sprite;
    public Color corDesligado = new Color(0.6f, 0.6f, 0.6f, 0.35f);
    public Color corLigado = new Color(0.2f, 1f, 1f, 1f);

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (GameManager.instancia != null)
        {
            GameManager.instancia.portal = this;
            Fase fase = GameManager.instancia.FaseAtual();
            if (fase != null)
            {
                tempoRestante = fase.tempo_portal;
            }
        }
        sprite.color = corDesligado;
    }

    void Update()
    {
        Carregar(Time.deltaTime);
        // gira mais rapido quando esta ligado
        float giro = ativo ? 120 : 20;
        transform.Rotate(0, 0, giro * Time.deltaTime);
    }

    public void Carregar(float tempo)
    {
        if (ativo)
        {
            return;
        }
        tempoRestante -= tempo;
        if (tempoRestante <= 0)
        {
            tempoRestante = 0;
            ativo = true;
            if (sprite != null)
            {
                sprite.color = corLigado;
            }
        }
    }
}
