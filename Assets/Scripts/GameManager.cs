using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI References")]
    public TextMeshProUGUI scoreText; // Ekranda xalı göstərən tekst

    [Header("Effects")]
    public GameObject explosionVFX; // Düşmən üçün (Partlayış)
    public GameObject successVFX;   // Çatdırılma üçün (Ulduzlar/Yaşıl işıq)

    private int currentScore = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount, Vector3 pos, TargetType types)
    {
        currentScore += amount;
        UpdateScoreUI();

        InstantiateParticle(pos, types);
    }
    public void InstantiateParticle(Vector3 pos, TargetType types)
    {
        GameObject effectToSpawn = (types == TargetType.Enemy) ? explosionVFX : successVFX;

        if (effectToSpawn != null)
        {
            Instantiate(effectToSpawn, pos, transform.rotation);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = currentScore.ToString("0000"); // 0000 formatında (məs: 0150)
    }
}