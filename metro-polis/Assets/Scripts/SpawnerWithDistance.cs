using UnityEngine;

public class SpawnerWithDistance : MonoBehaviour
{
    //Varible que contiene el objeto que representa el metro
    public GameObject metro;
    //Variable que contiene el metro que actualmente se spawneo
    public GameObject metroActual;
    //Variable que controla la velocidad del metro
    public float veloMetro=1f;
    //Variable que controla la cantidad de tiempo entre que aparece un metro
    public float timeMetro;
    //Variable que contiene la maxima velocidad que puede llegar a alcanzar el metro
    public float maxVelo;
    //Variable que contiene el tiempo minimo en el cual el metro aparece entre intervalos
    public float minTime;
    //Variable que autoriza la aparicion y desaparicion
    private bool Sp = true;
    //Variable que contiene el puntos en el cual el metro spawnea
    public Transform puntoPartida;
    //Punto en el cual el metro desaparece
    public Transform puntoFinal;
    //Cronometro
    public float cronos=0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Primero tomamos el tiempo con el cronometro
        cronos += Time.deltaTime;
        //Aumentamos la velocidad
        float velAumento = veloMetro - (0.5f * Time.deltaTime);
        //Disminucion de tiempo en el cual aparece y aparece
        float timeDismi= timeMetro-(0.5f*Time.deltaTime);
        //Cambiamos la velocidad
        veloMetro = Mathf.Max(velAumento,maxVelo);
        //Cambiamos el tiempo de aparicion
        timeMetro = Mathf.Max(timeDismi, minTime);
        //Llamamos a la aparicion
        SpawnDistance();

    }

    private void SpawnDistance()
    {
        //Si se esta autorizado para spawnear entonces hacemos aparecer 
        if (Sp)
        {
            //Hacemos que el tiempor avance
            cronos += Time.deltaTime;
            //Si el tiempo que ha pasado es mayor que el previsto, entonces hacemos aparicion
            if (timeMetro < cronos)
            {
                //Hacemos aparecer un nuevo metro
                Spawn();
                //Desactivamos la capacidad de desaparecer
                Sp = false;
            }
        }
        if (metroActual != null)
        {
            //Llamamos a destroy por si ya se llega a destruir el metro
            DestruccionMetro();
        }

    }

    private void Spawn()
    {
        //Si el cronometro llega a la cifra indicada para aparecer, entonces aparece el metro
        if (cronos > timeMetro)
        {
            //Hacemos aparecer el metro
            metroActual = Instantiate(metro, puntoPartida.position, Quaternion.identity);
            //Obtenemos el rigidbody del metro actual 
            Rigidbody2D rbMetro = metroActual.GetComponent<Rigidbody2D>();
            //Modificamos la velocidad
            rbMetro.linearVelocity = Vector2.left * veloMetro;
            //Ponemos el cronometro en 0
            cronos = 0f;
            //Obtenemos el componente del audiosourse
            AudioSource audio= metroActual.GetComponent<AudioSource>();
            //Ahora reproducimos el audio
            audio.Play();
        }
    }

    private void DestruccionMetro()
    {
        //Primero vemos si el metro llego o supero su punto de destruccion
        if (puntoFinal.position.x < metroActual.transform.position.x && !Sp)
        {
            //Destruimos el metro actual
            Destroy(metroActual);
            //Activamos la capacidad de aparecer
            Sp = true;
        }
    }
}
