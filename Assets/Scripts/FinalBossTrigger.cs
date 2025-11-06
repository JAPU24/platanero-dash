using UnityEngine;
using System.Collections;

public class FinalBossController : MonoBehaviour
{
    [Header("Orden de aparición")]
    public GameObject bossCacique;
    public GameObject bossBeetle;
    public GameObject bossMedusa;
    public GameObject finalGoal;

    private int bossesDefeated = 0;
    private bool isTransitioning = false;

    void Start()
    {
        bossCacique.SetActive(false);
        bossBeetle.SetActive(false);
        bossMedusa.SetActive(false);
        if (finalGoal) finalGoal.SetActive(false);
    }

    // 🔹 Cuando muere un boss
    public void NotifyBossDefeated()
    {
        if (isTransitioning) return; // evita dobles llamadas
        isTransitioning = true;

        bossesDefeated++;
        Debug.Log($"Jefes derrotados: {bossesDefeated}");

        StartCoroutine(ActivateNextBossAfterDelay());
    }

    private IEnumerator ActivateNextBossAfterDelay()
    {
        yield return new WaitForSeconds(2f); // espera antes de activar al siguiente
        isTransitioning = false;

        switch (bossesDefeated)
        {
            case 1:
                bossBeetle.SetActive(true);
                Debug.Log("Boss Beetle activado después del Cacique");
                break;
            case 2:
                bossMedusa.SetActive(true);
                Debug.Log("Boss Medusa activada después del Beetle");
                break;
            case 3:
                if (finalGoal) finalGoal.SetActive(true);
                Debug.Log("Todos los bosses derrotados, Goal activado!");
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            bossCacique.SetActive(true);
            Debug.Log("Batalla final iniciada — Boss Cacique activado");
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
