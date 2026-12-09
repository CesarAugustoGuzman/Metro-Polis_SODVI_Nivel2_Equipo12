using TMPro;
using UnityEngine;

public class GuardarDatos : MonoBehaviour
{
    // Variable que contiene los puntos guardados
    private float puntos;
    // Objeto que nos da puntos
    public TextMeshProUGUI puntuacion;
    void Start()
    {
        //Primero obtenemos los puntos ya guardados
        puntos = PlayerPrefs.GetFloat("puntos", 0f);
        //Lo mostramos
        puntuacion.text= puntos.ToString("F0");

    }

    public void GuardarData()
    {
        //Primero cambiamos el valor guardado de los puntos
        PlayerPrefs.SetFloat("puntos", puntos);
        //Luego los guardamos
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        // Si los puntos aumentan entonces modificamos los puntos
        if (puntos != int.Parse(puntuacion.text))
        {
            //Actalizamos los puntos
            puntos = int.Parse(puntuacion.text);
        }  
    }
}
