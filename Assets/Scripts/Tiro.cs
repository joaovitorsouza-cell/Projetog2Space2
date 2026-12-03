using UnityEngine;

public class Tiro : MonoBehaviour
{
    public float velocidade = 12;

    void Update()
    {
        transform.position += Vector3.up * velocidade * Time.deltaTime;

        // saiu da tela por cima
        if (transform.position.y > 7)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.gameObject.tag == "Meteoro")
        {
            Destroy(obj.gameObject);
            Destroy(gameObject);
        }
    }
}
