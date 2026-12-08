using UnityEngine;

public class Electrificado : MonoBehaviour
{
    // Variable que contiene el control de los botones
    public Control_Botones control;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Si el personaje esta en contacto con el objeto electrificado, pierde
        if (collision.gameObject.CompareTag("Player"))
        {
            // Activamos la pantalla de perdida
            control.Perdiste();
        }
        // Si alguno de los enemigos cae en el suelo electrificado, entonces muere
        if (!(gameObject.CompareTag("Multitud") || gameObject.CompareTag("Rata") || gameObject.CompareTag("Cucaracha")) &&(collision.gameObject.CompareTag("Multitud") || collision.gameObject.CompareTag("Rata")|| collision.gameObject.CompareTag("Cucaracha")))
        {
            Destroy(collision.gameObject);
        }
    }
}
