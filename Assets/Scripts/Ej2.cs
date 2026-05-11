using Unity.VisualScripting;
using UnityEngine;

public class Ej2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    int[] daños = { 15, 25, 35 };
    void Start()
    {
        int TotalDamage = 0;

        {
            foreach (int daño in daños)

            {

                TotalDamage += daño;
            }
        }

        Debug.Log("El daño que acumla es: " + TotalDamage);



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
