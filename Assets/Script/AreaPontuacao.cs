using UnityEngine;

public class AreaPontuacao : MonoBehaviour
{
    [Header("Valor dessa área")]
    public int valorPontos = 10;

    private SistemaPontuacao sistema;

    void Start()
    {
        sistema = FindAnyObjectByType<SistemaPontuacao>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bola"))
        {
            // Soma pontos
            sistema.AdicionarPontos(valorPontos);

            //Destroy(other.gameObject);

        }
    }
}
