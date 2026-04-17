using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    // Variables visibles en el Inspector
    public string nombre;
    public int edad;
    public float estatura;
    public bool esONoDonante;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Mi nombre es " + nombre + 
                  ", tengo " + edad + 
                  ", mido " + estatura + 
                  " metros y es " + esONoDonante + 
                  " que soy donante de órganos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}