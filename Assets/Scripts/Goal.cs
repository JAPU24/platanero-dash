using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [Tooltip("Nombre de la siguiente escena (opcional si usas detección automática)")]
    public string nextSceneManual;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {
        // Si escribiste manualmente un nombre, usar ese
        if (!string.IsNullOrEmpty(nextSceneManual))
        {
            SceneManager.LoadScene(nextSceneManual);
            return;
        }

        // Detectar el nombre actual
        string currentScene = SceneManager.GetActiveScene().name;

        // Si el nombre empieza con "Level"
        if (currentScene.StartsWith("Level"))
        {
            // Extraer el número (por ejemplo, "1", "2", "3")
            string numberStr = currentScene.Replace("Level", "");
            int levelNum;
            if (int.TryParse(numberStr, out levelNum))
            {
                int nextLevel = levelNum + 1;
                string nextScene = "Level" + nextLevel;

                // Cargar la siguiente escena si existe
                if (Application.CanStreamedLevelBeLoaded(nextScene))
                {
                    SceneManager.LoadScene(nextScene);
                }
                else
                {
                    // Si no hay más niveles, ir al menú
                    SceneManager.LoadScene("VictoryScene");
                }
            }
            else
            {
                Debug.LogWarning("No se pudo interpretar el número del nivel actual.");
            }
        }
        else
        {
            Debug.LogWarning("Esta escena no sigue el formato 'Level#'. Usa nextSceneManual.");
        }
    }
}
