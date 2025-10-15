using UnityEngine;
using TMPro; // para usar TextMeshProUGUI

public class GameManager : MonoBehaviour
{
    public static GameManager instancia; // Singleton para acceder desde cualquier script
    public TextMeshProUGUI textoPuntos;
    private int puntos = 0;

    void Awake()
    {
        instancia = this;
    }

    public void SumarPunto()
    {
        puntos++;
        textoPuntos.text = "Puntos: " + puntos;
    }
}
