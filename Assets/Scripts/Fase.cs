[System.Serializable]
public class Fase
{
    public string nome;
    public float tempo_portal;
    public float intervalo_meteoros;
    public float velocidade_meteoros;

    public Fase(string nome, float tempo_portal, float intervalo_meteoros, float velocidade_meteoros)
    {
        this.nome = nome;
        this.tempo_portal = tempo_portal;
        this.intervalo_meteoros = intervalo_meteoros;
        this.velocidade_meteoros = velocidade_meteoros;
    }
}
