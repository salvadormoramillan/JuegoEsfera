using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Cargar la escena del juego
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    // Cargar la escena de créditos
    public void Creditos()
    {
        SceneManager.LoadScene("PantallaCreditos");
    }

    // Salir del juego
    public void Salir()
    {
        Debug.Log("Saliendo del juego..."); // Para pruebas en el editor
        Application.Quit();
    }
}

