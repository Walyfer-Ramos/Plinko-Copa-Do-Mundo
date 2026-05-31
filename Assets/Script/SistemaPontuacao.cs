using TMPro;
using UnityEngine;

public class SistemaPontuacao : MonoBehaviour
{
    
    [Header("Ponruação Atual")]
    public int pontos = 0;

    [Header("Texto da UI")]
    public TextMeshProUGUI textoPontos;
    public TextMeshProUGUI pontuacaoFinal;





    public void AdicionarPontos(int valor)
    {
        pontos += valor;

        AtualizarPontos();

        Debug.Log("Pontos "+ pontos);
    }

    void AtualizarPontos()
    {
        textoPontos.text = "PONTOS: " + pontos;
        //pontuacaoFinal.text = "SUA PONTUAÇÃO " + pontos;

        pontuacaoFinal.text = pontos.ToString();

    }

}
