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

    [Header("Boost & Airbrake")]
    public float boostMultiplier = 2f;      // Sürət neçə qat artsın
    public float airbrakeMultiplier = 0.5f; // Sürət neçə qat azalsın
    public float normalFOV = 60f;           // Standart kamera bucağı
    public float boostFOV = 80f;            // Boost zamanı FOV
    public float airbrakeFOV = 50f;         // Əyləc zamanı FOV
    public float fovTransitionSpeed = 5f;   // Keçid yumşaqlığı
}