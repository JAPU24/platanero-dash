using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Retry()
    {
        string targetLevel = "Level1"; // valor por defecto


        if (GameManager.Instance != null)
        {
            switch (GameManager.Instance.lastBossDefeated)
            {
                case 1: targetLevel = "Level4"; break;
                case 2: targetLevel = "Level7"; break;
                case 3: targetLevel = "Level10"; break;
                default: targetLevel = "Level1"; break;
            }

            GameManager.Instance.lives = 3;
            GameManager.Instance.coins = 0;
            GameManager.Instance.playerDamage = 1;
            GameManager.Instance.lastCheckpoint = Vector2.zero;

            SceneManager.LoadScene(targetLevel);
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
            Debug.Log("Retry presionado. Boss derrotado: " + (GameManager.Instance != null ? GameManager.Instance.lastBossDefeated : -1));


    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
