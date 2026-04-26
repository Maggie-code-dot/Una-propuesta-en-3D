using UnityEngine;
using UnityEngine.SceneManagement; // Para cambiar escenas

public class ControladorMenu : MonoBehaviour
{
    public void EmpezarJuego()
    {
        // "SampleScene" es el nombre de la escena
        SceneManager.LoadScene("SampleScene");
    }
}