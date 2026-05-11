using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;



public class ProjecttARRAY : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<string> nombres = new List<string> { "A", "B", "C", "D" };

    void Start()
    {
        int i  = 0;
        while (i < nombres.Count)
        {
            Debug.Log(nombres[i]);
            if (nombres[i] == "C")
            {

                Debug.Log("El elemento C se encuentra en la posición " + i);
            }

            i++;     
                    
                    
                    
                    
        }
    
    
    
    
    
    }







    // Update is called once per frame
    void Update()
    {
        
    }
}
