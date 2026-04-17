using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    // Variables de distintos tipos
    int numero = 10;
    float decimalNumero = 5.5f;
    string texto = "Hola Unity";
    bool esVerdadero = true;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Int: " + numero);
        Debug.Log("Float: " + decimalNumero);
        Debug.Log("String: " + texto);
        Debug.Log("Bool: " + esVerdadero);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}