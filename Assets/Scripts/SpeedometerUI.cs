using TMPro;
using UnityEngine;

public class SpeedometerUI : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private ShipController controller;
    [SerializeField] private ShipSettings settings;
    [SerializeField] private TextMeshProUGUI speedText;

    [Header("Settings")]
    [SerializeField] private float speedUnitMultiplier = 10f; // Sür?ti 480 km/h kimi göst?rm?k üçün
    [SerializeField] private float updateSmoothness = 10f;
    [SerializeField] private bool addJitter = true;

    private float _displayedSpeed;

    void Update()
    {
        if (controller == null || speedText == null || settings == null) return;

        // 1. Fiziki sür?ti al?r?q
        // finalSpeed = forwardSpeed * externalSpeedMultiplier
        float targetSpeed = settings.forwardSpeed * controller.GetSpeedMultiplier() * speedUnitMultiplier;

        // 2. R?q?min keçidini yum?ald?r?q (Lerp)
        _displayedSpeed = Mathf.Lerp(_displayedSpeed, targetSpeed, Time.deltaTime * updateSmoothness);

        // 3. Realizm üçün kiçik Jitter (titr?m?) ?lav? edirik
        float finalValueToShow = _displayedSpeed;
        if (addJitter && controller.GetSpeedMultiplier() > 0.1f)
        {
            finalValueToShow += Random.Range(-0.5f, 0.5f);
        }

        // 4. Ekranda göst?rm?k (M?s?l?n: "482")
        speedText.text = finalValueToShow.ToString("F0");
    }
}