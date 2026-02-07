using UnityEngine;

public class ShipEffects : MonoBehaviour
{
    [Header("References")]
    public ShipController shipController; // Əsas hərəkət scripti
    public Transform shipModel;           // Balacalaşacaq gəmi modeli
    public Camera mainCamera;             // FOV dəyişəcək kamera
    public ShipSettings settings;         // Ayarlar faylı

    // Hədəf dəyərlər (Hara çatmaq istəyirik?)
    private float targetFOV;
    private float targetSpeedMult = 1f;
    private Vector3 targetScaleVec;

    // Gəminin oyun başlayandakı orijinal ölçüsünü yadda saxlayırıq
    private Vector3 initialScale;

    void Start()
    {
        // Başlanğıc dəyərləri təyin edirik
        if (settings != null)
        {
            targetFOV = settings.normalFOV;
            targetSpeedMult = 1f;
            targetScaleVec = Vector3.one * settings.normalScale;
        }

        if (shipModel != null)
        {
            initialScale = shipModel.localScale;
            // Əgər normalScale 1-dən fərqlidirsə, başlanğıcda tətbiq edirik
            shipModel.localScale = initialScale * settings.normalScale;
        }

        if (mainCamera != null && settings != null)
        {
            mainCamera.fieldOfView = settings.normalFOV;
        }
    }

    void Update()
    {
        if (settings == null) return;

        float smoothTime = Time.deltaTime * settings.fovTransitionSpeed;

        // 1. KAMERA FOV (Yumşaq keçid)
        if (mainCamera != null)
        {
            mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, smoothTime);
        }

        // 2. GƏMİ SCALE (Yumşaq keçid - YENİ!)
        if (shipModel != null)
        {
            // Orijinal ölçünü hədəf miqyasla vururuq
            Vector3 finalTargetScale = initialScale * settings.targetScaleMultCurrent;
            shipModel.localScale = Vector3.Lerp(shipModel.localScale, finalTargetScale, smoothTime);
        }

        // 3. SÜRƏT MƏLUMATINI ANA SCRİPTƏ ÖTÜRMƏK
        if (shipController != null)
        {
            // Hazırkı sürət çarpanını yavaş-yavaş hədəfə çatdırırıq
            float currentMult = Mathf.Lerp(shipController.GetSpeedMultiplier(), targetSpeedMult, smoothTime);
            shipController.SetSpeedMultiplier(currentMult);
        }
    }

    // --- UI DÜYMƏLƏRİNİN ÇAĞIRACAĞI FUNKSİYALAR ---

    // Boost düyməsi basılanda
    public void ActivateBoost()
    {
        targetFOV = settings.boostFOV;
        targetSpeedMult = settings.boostMultiplier;
        settings.targetScaleMultCurrent = settings.boostScale; // Hədəf: Balaca ölçü
    }

    // Airbrake düyməsi basılanda
    public void ActivateAirbrake()
    {
        targetFOV = settings.airbrakeFOV;
        targetSpeedMult = settings.airbrakeMultiplier;
        settings.targetScaleMultCurrent = settings.airbrakeScale; // Hədəf: Böyük ölçü
    }

    // Düymələr buraxılanda (Normallaşma)
    public void DeactivateAll()
    {
        targetFOV = settings.normalFOV;
        targetSpeedMult = 1f;
        settings.targetScaleMultCurrent = settings.normalScale; // Hədəf: Normal ölçü
    }
}