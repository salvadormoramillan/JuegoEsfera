using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemigo : MonoBehaviour
{
    public Transform jugador;      // referencia al jugador
    public float velocidad = 3f;   // velocidad de persecución

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (jugador == null) return;

        
        Vector3 direccion = (jugador.position - transform.position).normalized;
        direccion.y = 0; 

        transform.position += direccion * velocidad * Time.fixedDeltaTime;

        transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Jugador"))
        {
            SceneManager.LoadScene("Nivel1");
        }
    }
}
