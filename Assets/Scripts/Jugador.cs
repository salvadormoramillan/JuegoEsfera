using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class jugador : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 5;
    public Vector2 moveInput;
    private float movementX;
    private float movementY;
    private int cubosRestantes;


    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cubosRestantes = GameObject.FindGameObjectsWithTag("Cubos").Length;
    }

    void OnMove(InputValue movimientoValue)
    {
        moveInput = movimientoValue.Get<Vector2>();
        movementX = moveInput.x;
        movementY = moveInput.y;
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.linearVelocity = movement * velocidad; 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubos"))
        {
            Destroy(collision.gameObject);
            cubosRestantes--;

            if (GameManager.instancia != null)
            {
                GameManager.instancia.SumarPunto();
            }

            if (cubosRestantes <= 0)
            {
                CambiarEscena();
            }
        }
    }

    void CambiarEscena()
    {
        int escenaActual = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(escenaActual + 1);
    }
    
}