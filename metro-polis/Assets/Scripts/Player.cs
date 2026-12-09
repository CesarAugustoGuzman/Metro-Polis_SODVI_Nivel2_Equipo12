using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    //Variable que contiene la velocidad de movimeinto lateral
    public float veloMove = 5f;
    //Variable que contiene la velocidad de salto
    public float veloSalto = 10f;
    //Variable que da capatidad de saltar
    private bool salto = true;
    //Variable que contiene las propiedades fisicas
    Rigidbody2D rb;
    //Variable que contiene el animador del personaje
    public Animator animador;
    //Camara 1 que que vizualiza al personaje
    public Camera cam1;
    //Objeto auxiliar que los da una referencia para la ubicacion
    public GameObject auxPosition;
    //Variable que contiene la posicicon del objeto auxiliar
    Transform transAux;
    //Variable auxiliar que contiene la posicion en la cual se empieza a mover la camara
    Vector3 puntoMove;
    // Variable que contiene el sonido de salto
    public AudioSource saltito;
    //Variable que contiene el sonido de una moneda
    public AudioSource moneda;


    void Start()
    {
        //Primero obtenemos las propiedades fisicas
        rb = GetComponent<Rigidbody2D>();
        //Obtenemos el transform del auxiliar
        transAux = cam1.GetComponent<Transform>();
        //Punto donde se empieza a mover la camara
        puntoMove=auxPosition.transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //  Verifiquelos que este en una plataforma, el piso o en un obstaculos
        if (collision.gameObject.CompareTag("Piso") || collision.gameObject.CompareTag("Plataforma")|| collision.gameObject.CompareTag("Obstaculo"))
        {
            //Autorizamos salto
            salto = true;
        }
        else
        {
            //Denegamos el salto
            salto=false;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //Verificamos si salimos de el piso o plataforma
        if(collision.gameObject.CompareTag("Piso") || collision.gameObject.CompareTag("Plataforma")|| collision.gameObject.CompareTag("Obstaculo"))
        {
            //Denegamos el salto
            salto = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos que estamos entrando en una moneda
        if (collision.gameObject.CompareTag("moneda"))
        {
            //Ahora hacemos sonar el audio de la moneda
            moneda.Play();
        }
    }

    void Update()
    {
        ///
        //Primero verificamos si el personaje esta cayendo
        //if (rb.linearVelocityY < 0)
        //{
            // Si esta cayendo, entonces aumentamos la escala gravitacional
            //rb.gravityScale = 9.81f;
        //}
        //else
        //{
            //Si no esta cayendo, entonces la escala la mantenemos como estandar
            //rb.gravityScale = 1;
        //}
       
        //Primero analizamos si solo 1 o 2 estan tocando la pantalla
        if (Input.touchCount == 1)
        {
            //Primwero declaramos una variable que contenga el unico toque que tenemos
            Touch toque = Input.GetTouch(0);
            //Luego hacemos un vector que contenga la ubicacion del toque
            Vector2 posicionActual = Camera.main.ScreenToWorldPoint(toque.position);
            //Si el toque esta mas a la derecha que el objeto de referencia, entonces movemos el objeto a la derecha
            if (transAux.position.x < posicionActual.x)
            {
                //Si el toque esta en su fase final, entonces la velocidad del personaje es 0
                if (toque.phase == TouchPhase.Ended)
                {
                    //Cambiamos la velocidad a 0
                    rb.linearVelocityX = 0f;
                }
                else
                {
                    //Cambiamos la velocidad
                    rb.linearVelocityX = veloMove;
                    //Si la el personaje apuntaba para atras, hacemos que vea para adelante
                    if (transform.localScale.x < 0)
                    {
                        // Cambiamos la orientacion del personaje
                        transform.localScale = new Vector3(-1 * transform.localScale.x, transform.localScale.y, transform.localScale.z);
                    }
                }
            }
            //Si el toque esta mas a la izquierda que el objeto de referencia, entonces movemos el objeto a la izquierda
            if (posicionActual.x < transAux.position.x)
            {
                //Si el toque esta en su posicion final, entonces ponemos la velocidad como 0
                if (toque.phase == TouchPhase.Ended)
                {
                    //Cambiamos velocidad a 0
                    rb.linearVelocityX = 0f;
                }
                else // Si no, su condicion es normal
                {
                    //Cambiamos la velocidad
                    rb.linearVelocityX = -veloMove;
                    //Si el personaje estaba apuntando para adelante, entonces hacemos que vea para atras
                    if (0 < transform.localScale.x)
                    {
                        //Hacemos que vea paea atras
                        transform.localScale = new Vector3(-1 * transform.localScale.x, transform.localScale.y, transform.localScale.z);
                    }
                }

            }
        }
        //Definimos que pasara si hay dos toques en la pantalla
        if (Input.touchCount == 2)
        {
            //Definimos una variable que contenga el primer toque
            Touch toque1 = Input.GetTouch(0);
            //Definimos una segunda variable que tenga el segundo toque
            Touch toque2 = Input.GetTouch(1);
            // Obtenemos la posicion del primer toque con la camara
            Vector2 posicion1 = Camera.main.ScreenToWorldPoint(toque1.position);
            // Obtenemos la posicion del segundo toque con la camara
            Vector2 posicion2 = Camera.main.ScreenToWorldPoint(toque2.position);
            //Si cada un toque esta a la derecha y el otro a la izquierda, entonces se da el salto
            if(((posicion1.x<transAux.position.x && transAux.position.x < posicion2.x) || (posicion2.x < transAux.position.x && transAux.position.x<posicion1.x)) && Mathf.Abs(rb.linearVelocityY) < 0.01f&&salto==true)
            {
                //Iniciamos el sonido de salto
                saltito.Play();
                //Cambiamos la velocidad en y
                rb.linearVelocityY = veloSalto;
                //Cambiamos la capacidad de salto a false
                salto = false;
            }
        }
        // Cmabiamos la condicion para que se de la animacion de movimeinto en el personaje
        animador.SetFloat("move",rb.linearVelocityX);
        
    }
}
