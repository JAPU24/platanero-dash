using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI livesText;

    void Update()
    {
        if (GameManager.Instance != null)
        {
            coinsText.text = "Monedas: " + GameManager.Instance.coins.ToString();
            livesText.text = "Vidas: " + GameManager.Instance.lives.ToString();
        }
    }
}
