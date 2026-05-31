using System.Collections;
using UnityEngine;

public class AtivarPontuacao : MonoBehaviour
{
    public SpawnPorClique spawnPorClique;

    [Header("Popup Final")]
    public GameObject popupFinal;

    [Header("Tempo para aparecer")]
    public float contagem = 3.5f;

    private bool mensagemAtivada = false;

    void Update()
    {
        VerificarQuantidadeDeBolas();
    }

    void VerificarQuantidadeDeBolas()
    {
        if (!mensagemAtivada && spawnPorClique.bolasqnt >= 5)
        {
            mensagemAtivada = true;

            StartCoroutine(TempoDeEspera());
        }
    }

    IEnumerator TempoDeEspera()
    {
        yield return new WaitForSeconds(contagem);

        if (popupFinal != null)
        {
            popupFinal.SetActive(true);
        }
    }
}