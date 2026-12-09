using UnityEngine;
using UnityEngine.SceneManagement;

public class Ganador : MonoBehaviour
{
    //Variable que contiene la escena actual en la que se encuentra
    private string sceneActual;
    //Variable que contiene el script que tiene el comando ganador
    public Control_Botones control;
    //Variable que contiene el transform del jugador
    public Transform Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Primero obtenemos la escena actual
        Scene scene = SceneManager.GetActiveScene();
        //Luego obtenemos el nombre
        sceneActual= scene.name;
    }

    // Update is called once per frame
    void Update()
    {
        //Revisamos que el jugador pase el punto de ganador
        if (transform.position.x < Player.position.x)
        {
            //Activamos el panel de ganador
            control.Ganaste();
            //Determinamos que hacer dependiendo del caso
            switch (sceneActual)
            {
                //Caso donde ganamos el nivel 1
                case "SampleScene":
                    //Activamos el ingreso al nivel 2
                    PlayerPrefs.SetFloat("Estado_N2", 1);
                    break;
                //Caso donde ganamos el nivel 2
                case "Nivel2":
                    //Activamos el ingreso al nivel 3
                    PlayerPrefs.SetFloat("Estado_N3", 1);
                    break;
            }
        }
    }
}
