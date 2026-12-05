// Unity 2022+, C#, UI Manager
// Attach ke GameObject "UIManager" — singleton

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public Slider healthBar;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI speedText;
    public GameObject enterPrompt;
    public TextMeshProUGUI wantedText;

    [Header("Minimap")]
    public RawImage minimapImage;
    public Transform minimapPlayer;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthBar != null)
            healthBar.value = current / max;
    }

    public void UpdateAmmo(int current, int mag, int reserve)
    {
        if (ammoText != null)
            ammoText.text = $"{current}/{mag} | {reserve}";
    }

    public void UpdateSpeed(float speed)
    {
        if (speedText != null)
            speedText.text = $"{Mathf.RoundToInt(speed)} km/h";
    }

    public void ShowEnterPrompt(bool show)
    {
        if (enterPrompt != null)
            enterPrompt.SetActive(show);
    }

    public void UpdateWanted(int level)
    {
        if (wantedText != null)
            wantedText.text = "★".PadRight(level, '★').PadRight(5, '☆');
    }
}
