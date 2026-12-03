using UnityEngine;

public class GeradorMeteoros : MonoBehaviour
{
    public GameObject[] prefabsMeteoro;
    public float intervalo = 1.2f;
    public float velocidade = 3;
    public float limiteX = 8;
    public float alturaInicial = 6;
    public GameManager gameManager;
    private float contador = 0;

    void Start()
    {
        // meteoros nascem em toda a largura da tela
        if (Camera.main != null)
        {
            limiteX = Camera.main.orthographicSize * Camera.main.aspect;
        }
        gameManager = GameManager.instancia;
        if (gameManager != null)
        {
            Fase fase = gameManager.FaseAtual();
            if (fase != null)
            {
                intervalo = fase.intervalo_meteoros;
                velocidade = fase.velocidade_meteoros;
            }
        }
    }

    void Update()
    {
        Contar(Time.deltaTime);
    }

    // quando o portal ja esta ligado nao nascem mais meteoros
    public bool PodeGerar()
    {
        if (gameManager != null && gameManager.portal != null && gameManager.portal.ativo)
        {
            return false;
        }
        return true;
    }

    public void Contar(float tempo)
    {
        contador += tempo;
        if (contador >= intervalo)
        {
            contador = 0;
            if (PodeGerar())
            {
                CriarMeteoro();
            }
        }
    }

    void CriarMeteoro()
    {
        int sorteio = Random.Range(0, prefabsMeteoro.Length);
        Vector2 posicao = new Vector2(Random.Range(-limiteX, limiteX), alturaInicial);
        GameObject novo = Instantiate(prefabsMeteoro[sorteio], posicao, Quaternion.identity);

        // cada meteoro tem um tamanho e uma velocidade um pouco diferentes
        float tamanho = Random.Range(0.7f, 1.3f);
        novo.transform.localScale = new Vector3(tamanho, tamanho, 1);
        Meteoro meteoro = novo.GetComponent<Meteoro>();
        meteoro.velocidade = velocidade * Random.Range(0.8f, 1.2f);
        meteoro.giro = Random.Range(-90, 90);
    }
}
