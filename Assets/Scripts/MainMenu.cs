using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI (opcional)")]
    public Button continueButton;
    public TextMeshProUGUI versionText;

    [Header("Escenas")]
    public string firstLevel = "Level1";

    void Start()
    {
        // Mostrar versión opcional
        if (versionText) versionText.text = "v1.0";

        // Habilitar/Deshabilitar “Continuar” según progreso guardado en GameManager
        if (continueButton)
        {
            bool canContinue = GameManager.Instance != null && GameManager.Instance.lastBossDefeated > 0;
            continueButton.interactable = canContinue;
        }

        // Seguridad: asegurar tiempo normal si vienes de un pause
        Time.timeScale = 1f;
    }

    // Nuevo juego: resetea y va al Level1
    public void NewGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetGame();
        }
        else
        {
            SceneManager.LoadScene(firstLevel);
        }
    }

    // Continuar: salta al mundo según boss superado
    public void ContinueGame()
    {
        string target = firstLevel;

        if (GameManager.Instance != null)
        {
            switch (GameManager.Instance.lastBossDefeated)
            {
                case 0: target = "Level1"; break;   // sin jefes aún
                case 1: target = "Level4"; break;   // tras Boss 1
                case 2: target = "Level7"; break;   // tras Boss 2 (si lo tienes)
                default: target = "Level1"; break;
            }
        }

        SceneManager.LoadScene(target);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Salir (solo funciona en build).");
    }
}
