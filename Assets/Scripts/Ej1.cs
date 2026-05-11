using UnityEngine;

public class Ej1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    int[] puntajes = { 0, 10, 20, 30 };
    void Start()
    {
        int i = 0;

        while (i < puntajes.Length)
        {

            Debug.Log("Puntaje completo " + i + ": " + puntajes[i]);
            i++;
        } 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
