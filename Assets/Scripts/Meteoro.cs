using UnityEngine;

public class Meteoro : MonoBehaviour
{
    public float velocidade = 3;
    public float giro = 60;

    void Update()
    {
        // desce e gira
        transform.position += Vector3.down * velocidade * Time.deltaTime;
        transform.Rotate(0, 0, giro * Time.deltaTime);

        // saiu da tela por baixo
        if (transform.position.y < -7)
        {
            Destroy(gameObject);
        }
    }
}
