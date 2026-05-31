using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocaDeCena : MonoBehaviour
{

    public string cena = "Game";

    public void TrocarCena()
    {
        SceneManager.LoadScene(cena);
    }
}
