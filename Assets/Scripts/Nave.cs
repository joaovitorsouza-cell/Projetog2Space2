using UnityEngine;
using UnityEngine.InputSystem;

public class Nave : MonoBehaviour
{
    public int vidas = 3;
    public float velocidade = 6;
    public float intervaloTiro = 0.25f;
    public float distanciaTeleporte = 3;
    public float recargaTeleporte = 5;
    public float tempoInvulneravel = 1.5f;
    public float tempoInvulneravelTeleporte = 0.3f;
    public float limiteX = 8;
    public float limiteY = 4.6f;
    public GameObject prefabTiro;
    public Rigidbody2D rig;
    public SpriteRenderer sprite;

    // contadores (quando chegam a 0 a acao esta liberada)
    public float contadorTeleporte = 0;
    public float contadorInvulneravel = 0;
    private float contadorTiro = 0;
    private float contadorPiscar = 0;

    private Vector2 direcao;
    private bool atirando = false;

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        if (Camera.main != null)
        {
            limiteX = Camera.main.orthographicSize * Camera.main.aspect - 0.4f;
            limiteY = Camera.main.orthographicSize - 0.4f;
        }
    }

    void Update()
    {
        rig.linearVelocity = direcao * velocidade;
        transform.position = PrenderNaTela(transform.position);

        AtualizarContadores(Time.deltaTime);

        // tiro: segurando espaco atira sempre que o intervalo termina
        if (atirando && contadorTiro <= 0)
        {
            Instantiate(prefabTiro, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
            contadorTiro = intervaloTiro;
        }

        // pisca enquanto estiver invulneravel
        if (EstaInvulneravel())
        {
            contadorPiscar -= Time.deltaTime;
            if (contadorPiscar <= 0)
            {
                sprite.enabled = !sprite.enabled;
                contadorPiscar = 0.1f;
            }
        }
        else
        {
            sprite.enabled = true;
        }
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        direcao = input.ReadValue<Vector2>();
    }

    public void OnAtirar(InputAction.CallbackContext input)
    {
        atirando = input.ReadValueAsButton();
    }

    public void OnTeleportar(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            Teleportar();
        }
    }

    public Vector2 PrenderNaTela(Vector2 posicao)
    {
        float x = Mathf.Clamp(posicao.x, -limiteX, limiteX);
        float y = Mathf.Clamp(posicao.y, -limiteY, limiteY);
        return new Vector2(x, y);
    }

    public Vector2 DestinoTeleporte(Vector2 posicao, Vector2 direcao)
    {
        // parada, a nave teleporta para a frente (para cima)
        if (direcao == Vector2.zero)
        {
            direcao = Vector2.up;
        }
        return PrenderNaTela(posicao + direcao.normalized * distanciaTeleporte);
    }

    public bool Teleportar()
    {
        if (contadorTeleporte > 0)
        {
            return false;
        }
        transform.position = DestinoTeleporte(transform.position, direcao);
        contadorTeleporte = recargaTeleporte;
        if (contadorInvulneravel < tempoInvulneravelTeleporte)
        {
            contadorInvulneravel = tempoInvulneravelTeleporte;
        }
        return true;
    }

    public void ReceberDano()
    {
        if (EstaInvulneravel() || vidas <= 0)
        {
            return;
        }
        vidas--;
        contadorInvulneravel = tempoInvulneravel;
        if (vidas == 0 && GameManager.instancia != null)
        {
            GameManager.instancia.GameOver();
        }
    }

    public bool EstaInvulneravel()
    {
        return contadorInvulneravel > 0;
    }

    public void AtualizarContadores(float tempo)
    {
        contadorTeleporte = Mathf.Max(0, contadorTeleporte - tempo);
        contadorInvulneravel = Mathf.Max(0, contadorInvulneravel - tempo);
        contadorTiro = Mathf.Max(0, contadorTiro - tempo);
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.gameObject.tag == "Meteoro")
        {
            ReceberDano();
            Destroy(obj.gameObject);
        }
        if (obj.gameObject.tag == "Finish" && GameManager.instancia != null)
        {
            GameManager.instancia.EntrarNoPortal();
        }
    }

    // se a nave ja estava parada em cima do portal quando ele ligou
    void OnTriggerStay2D(Collider2D obj)
    {
        if (obj.gameObject.tag == "Finish" && GameManager.instancia != null)
        {
            GameManager.instancia.EntrarNoPortal();
        }
    }
}
