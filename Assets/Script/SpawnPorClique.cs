//using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnPorClique : MonoBehaviour
{

    [Header("Prefab da Bola")]
    public GameObject bolaPrefab;

    [Header("Posição Y fica no spawn")]
    public float alturaSpawn = 10f;

    [Header("Limite Horizontal")]
    public float limiteEsquerda = -20f;
    public float limiteDireita = 20f;

    private int bolasMaximas = 5;

    public int bolasqnt = 0;


      private int contagemRegressiva = 5;
      public TextMeshProUGUI textoContagemRegressiva;



    void Update()
    {

        if(bolasqnt >= bolasMaximas)
        return;
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnarBola();
        }

        if(Touchscreen.current != null && 
        Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            SpawnarBolaTouch();
            
        }
    }

    void SpawnarBola()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector3 worldPos =
            Camera.main.ScreenToWorldPoint(
                new Vector3(mousePos.x, mousePos.y, 10f)
            );

        CriarBola(worldPos.x);
    }

    void SpawnarBolaTouch()
    {
        Vector2 touchPos =
            Touchscreen.current.primaryTouch.position.ReadValue();

        Vector3 worldPos =
            Camera.main.ScreenToWorldPoint(
                new Vector3(touchPos.x, touchPos.y, 10f)
            );

        CriarBola(worldPos.x);

    }

    void CriarBola(float posX)
    {
        posX = Mathf.Clamp(
            posX,
            limiteEsquerda,
            limiteDireita
        );

        Vector3 spawnPos = new Vector3(
            posX,
            alturaSpawn,
            0f
        );

        Instantiate(
            bolaPrefab,
            spawnPos,
            Quaternion.identity
        );
        bolasqnt++;

        ContagemRegressivaDeBolas();
    }

    void ContagemRegressivaDeBolas()
    {
       contagemRegressiva --;

        AtualizarTexto();

        Debug.Log("-1 chance");
    }

    void AtualizarTexto()
    {
        textoContagemRegressiva.text = "" + contagemRegressiva;
    }


}
