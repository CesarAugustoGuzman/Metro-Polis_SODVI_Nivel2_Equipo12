using TMPro;
using UnityEngine;

public class ContadorPuntos : MonoBehaviour
{
    // Variable que contiene la puntuacion del jugador
    public float puntos=0f;
    // Objeto que nos da puntos
    public TextMeshProUGUI puntuacion;
    //Variable que contiene el efecto de la modena
    public AudioSource monedita;
    void Start()
    {
        //Primero hacemos que los puntos sean igual al contador
        puntos = int.Parse(puntuacion.text);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        // Si la moneda esta en contacto con el prota, entonces sumamos los puntos
        if (collision.CompareTag("Player"))
        {
            //Hacemos que suene el efecto de la maoneda
            monedita.Play();
            //Convertimos loa puntos
            puntos=int.Parse(puntuacion.text);
            // Sumamos cinco puntos
            puntos += 5;
            // Cambiamos el texto que contiene la puntuacion
            puntuacion.text = puntos.ToString("F0");
            // Eliminamos el objeto
            gameObject.SetActive(false);
            //Destroy(gameObject);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
