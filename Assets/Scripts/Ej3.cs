using UnityEngine;

public class Ej3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int[] LifeEnemy = new int[5] { 200, 9, 50, -5, -20 };
    void Start()

    {
        int contador = 1;


        while (contador <= 10)

        {

            Debug.Log(contador);
            contador++;

        }

    }
   


    // Update is called once per frame
    void Update()
   
    {
        
    }
}
