using UnityEngine;

[CreateAssetMenu(fileName = "NewShipSettings", menuName = "SpaceDelivery/Ship Settings")]
public class ShipSettings : ScriptableObject
{
    [Header("Forward Movement")]
    public float forwardSpeed = 20f;

    [Header("Steering (Sürüşdürmə)")]
    public float steeringSpeed = 1.5f; // Barmağı çəkəndə nə qədər güclü reaksiya versin
    public float centeringSpeed = 3f;  // Əlini buraxanda mərkəzə qayıtma sürəti
    public float dragThreshold = 200f; // Ekran eninə görə həssaslıq (nə qədər dartanda tam dönsün)
    public float maxX = 8f;            // Yolun sərhədi

    [Header("Banking (Əyilmə)")]
    public float tiltAmount = 40f;    // Maksimum əyilmə bucağı
    public float tiltSpeed = 8f;      // Əyilmənin yumşaqlığı

    public float yawAmount = 20f;     // YENİ: Burnunu nə qədər çevirsin (Drift)

    [Header("Boost & Airbrake Effects")]
    // Sürət dəyişimi
    public float boostMultiplier = 2f;
    public float airbrakeMultiplier = 0.5f;

    [Header("Visual Effects (FOV & Scale)")]
    public float fovTransitionSpeed = 5f;   // Bütün effektlərin keçid yumşaqlığı

    // Kamera Bucağı (FOV)
    public float normalFOV = 60f;
    public float boostFOV = 80f;            // Uzaqlaşma hissi
    public float airbrakeFOV = 50f;         // Yaxınlaşma hissi

    // GƏMİ MİQYASI (Scale) - YENİ HİSSƏ
    public float normalScale = 1f;          // Öz ölçüsü
    public float boostScale = 0.85f;        // Boostda bir az balacalaşsın (məs: 85%)
    public float airbrakeScale = 1.05f;     // Əyləcdə bir az böyüsün (məs: 105%) - istəyə bağlı
                                            // ShipSettings.cs içində ən sona:
    [HideInInspector] public float targetScaleMultCurrent = 1f; // Scriptlər arası əlaqə üçün

    [Header("Combat & Detection System")]
    // Hədəf Aşkarlama
    public float detectionRange = 100f;   // Nə qədər uzağı görür?
    public float detectionAngle = 30f;    // Nə qədər geniş bucaqda "Lock" olur?

    // Raket (Missile) Ayarları
    public float missileSpeed = 25f;      // Raketin uçuş sürəti
    public float missileTurnSpeed = 5f;   // Raketin dönmə çevikliyi
    public float missileSpiralSpeed = 10f; // Spiral fırlanma tezliyi
    public float missileSpiralRadius = 0.5f; // Spiralın genişliyi
    public float missileLifeTime = 5f;    // Neçə saniyəyə yox olsun

    [Header("Level Spawning Settings")]
    public int enemyCount = 15;           // Neçə düşmən olsun?
    public int deliveryCount = 8;         // Neçə bağlama olsun?
    public Vector3 spawnAreaSize = new Vector3(50, 20, 300); // Spawner qutusunun ölçüsü
    public Vector3 spawnCenterOffset = new Vector3(0, 0, 150); // Gəmidən nə qədər irəlidə?
}