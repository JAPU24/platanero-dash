using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Final Boss Battle")]
    public int bossesDefeated = 0;
    public GameObject finalGoal; // ← arrastras el Goal del Level10 aquí


    [Header("Datos del jugador")]
    public int lives = 3;
    public int coins = 0;
    public int playerDamage = 1;

    [Header("Escenas principales")]
    public string firstLevel = "Level1";
    public string gameOverScene = "GameOver";
    public string mainMenuScene = "MainMenu";
    public string victoryScene = "VictoryScene";

    [Header("Progreso global")]
    public Vector2 lastCheckpoint;
    public int lastBossDefeated = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // ---------------- MONEDAS ----------------
    public void AddCoin(int amount)
    {
        coins += amount;
        Debug.Log("Monedas: " + coins);
    }

    // ---------------- VIDAS ----------------
    private bool isRespawning = false;

    public void LoseLife()
    {
        if (isRespawning) return; // evita múltiples llamadas seguidas
        isRespawning = true;

        lives--;
        Debug.Log("Vidas restantes: " + lives);

        if (lives <= 0)
        {
            StartCoroutine(HandleGameOver());
        }
        else
        {
            StartCoroutine(RespawnPlayerRoutine());
        }
    }

    private System.Collections.IEnumerator RespawnPlayerRoutine()
    {
        yield return new WaitForSeconds(0.3f); // pequeño delay antes del reload

        // Si hay checkpoint guardado, reaparece ahí
        if (lastCheckpoint != Vector2.zero)
        {
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.name);

            yield return null; // espera a que cargue

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = lastCheckpoint;
                Debug.Log("Reapareciendo en checkpoint local");
            }
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        yield return new WaitForSeconds(1f);
        isRespawning = false; // ya puede volver a recibir daño
    }

    private System.Collections.IEnumerator HandleGameOver()
    {
        Debug.Log("GAME OVER — vidas = 0");
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(gameOverScene);

        // Reinicia variables después de cargar la escena GameOver
        yield return null;
        lives = 3;
        coins = 0;
        playerDamage = 1;
        lastCheckpoint = Vector2.zero;
        //lastBossDefeated = 0;
        isRespawning = false;
    }



    // ---------------- CHECKPOINTS ----------------
    public void SetCheckpoint(Vector2 position)
    {
        lastCheckpoint = position;
    }

    public void SaveBossCheckpoint(int bossNumber)
    {
        if (bossNumber > lastBossDefeated)
        {
            lastBossDefeated = bossNumber;
            Debug.Log("Checkpoint global guardado tras derrotar Boss " + bossNumber);
        }
    }

    // ---------------- UTILIDADES ----------------
    public void ResetGame()
    {
        lives = 3;
        coins = 0;
        playerDamage = 1;
        lastCheckpoint = Vector2.zero;
        lastBossDefeated = 0;
        SceneManager.LoadScene(firstLevel);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    public void GoToVictory()
    {
        SceneManager.LoadScene(victoryScene);
    }

    public void BossDefeated()
    {
        bossesDefeated++;
        Debug.Log("Bosses derrotados: " + bossesDefeated);

        // Si los tres bosses fueron derrotados, activa el Goal
        if (bossesDefeated >= 3 && finalGoal != null)
        {
            finalGoal.SetActive(true);
            Debug.Log("Todos los bosses derrotados, Goal activado!");
        }
    }

}
