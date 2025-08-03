using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class TallerVariables : MonoBehaviour
{
    //Crear Variables
    //Nombre string
    //Vida entero
    //Tiempo 
    //Puntos entero
    [SerializeField]
    private int vida = 100;
    [SerializeField]
    private int puntos = 20;
    [SerializeField]
    private string nombre = "Cam";
    [SerializeField]
    private float tiempo = 60f;
    //Crear variables de textos 

    //TMP Nombre
    //TMP Vida
    //TMP Tiempo
    //TMP Puntos
    [SerializeField] private TMP_Text nombreTexto;
    [SerializeField] private TMP_Text vidaTexto;
    [SerializeField] private TMP_Text tiempoTexto;
    [SerializeField] private TMP_Text puntosTexto;


    // Start is called before the first frame update
    void Start()
    {
        nombreTexto.text = nombre;
        vidaTexto.text = "vida: " + vida.ToString();
        tiempoTexto.text = "tiempo: " + tiempo.ToString();
        puntosTexto.text = "puntos: " + puntos.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        tiempo -= Time.deltaTime;
        tiempoTexto.text = "tiempo: " + tiempo.ToString();
    }
}

