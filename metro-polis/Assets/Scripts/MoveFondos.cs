using UnityEngine;

public class MoveFondos : MonoBehaviour
{
    Vector3 posicionInicial;
    float posicionDesaparecer;
    float tamañoFondo;
    public GameObject[] fondo;
    public float veloMovimeinto;
    void Start()
    {
        posicionInicial = fondo[0].transform.position;
        tamañoFondo = fondo[0].GetComponent<SpriteRenderer>().bounds.size.x;
        posicionDesaparecer = posicionInicial.x - tamañoFondo;
        fondo[1].transform.position = new Vector3(posicionInicial.x + tamañoFondo, posicionInicial.y, posicionInicial.z);
        fondo[2].transform.position = new Vector3(posicionInicial.x + (2 * tamañoFondo), posicionInicial.y, posicionInicial.z);
        for (int i = 0; i < fondo.Length; i++)
        {
            Rigidbody2D rb2 = fondo[i].GetComponent<Rigidbody2D>();
            rb2.linearVelocityX = -veloMovimeinto;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < fondo.Length; i++)
        {
            if (fondo[i].transform.position.x <= posicionDesaparecer)
            {
                fondo[i].transform.position = new Vector3(fondo[(i + fondo.Length - 1) % fondo.Length].transform.position.x + tamañoFondo, posicionInicial.y, posicionInicial.z);
            }
        }
    }
}
