using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private LayerMask targetLayer;       // Hədəflərin Layer-i

    [Header("Dependencies")]
    public ShipSettings settings; // Bura Settings faylını at

    private Target currentTarget;
    private Camera mainCam; // Kameranı yadda saxlamaq üçün

    void Start()
    {
        // Kameranı əvvəldən götürürük ki, Update-də yormasın
        mainCam = Camera.main;
    }

    void Update()
    {
        FindBestTarget();
    }

    // Ən yaxşı hədəfi tapmaq üçün riyazi hesablama
    private void FindBestTarget()
    {
        if (settings == null) return;

        // 1. Dairəvi axtarış
        Collider[] hits = Physics.OverlapSphere(transform.position, settings.detectionRange, targetLayer);

        Target bestCandidate = null;
        float bestAngle = settings.detectionAngle; // Maksimum bucaq (bunda böyük olsa götürməyəcək)

        foreach (var hit in hits)
        {
            // Özümüzü hədəf seçməyək (ehtiyat üçün)
            if (hit.transform == transform) continue;

            Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;

            // 2. Bucağı yoxla
            float angle = Vector3.Angle(transform.forward, directionToTarget);

            // İlk yoxlama: Bucaq limitin içindədirmi?
            if (angle < bestAngle)
            {
                // --- YENİ HİSSƏ: EKRANDA GÖRÜNÜR? (ASADIN TƏLƏBİ) ---
                if (mainCam != null)
                {
                    // Hədəfin dünya koordinatını ekran koordinatına çevirir (0-1 arası)
                    Vector3 vp = mainCam.WorldToViewportPoint(hit.transform.position);

                    // Şərtlər:
                    // x və y 0-1 arasında olmalıdır (Ekran çərçivəsi)
                    // z > 0 olmalıdır (Kameranın qarşısında)
                    bool isOnScreen = vp.x > 0 && vp.x < 1 &&
                                      vp.y > 0 && vp.y < 1 &&
                                      vp.z > 0;

                    if (!isOnScreen) continue; // Əgər ekranda deyilsə, bunu HƏDƏF SAYMA!
                }
                // -----------------------------------------------------

                // Scripti yoxla
                Target targetScript = hit.GetComponent<Target>();
                if (targetScript != null)
                {
                    // Bu hədəf həm bucaqdadır, həm də ekrandadır -> Namizəd ola bilər
                    bestCandidate = targetScript;
                    bestAngle = angle; // Daha yaxşı bucaq tapdıq, növbətini bununla müqayisə edəcəyik
                }
            }
        }

        // 3. Hədəf dəyişibsə yenilə
        if (bestCandidate != currentTarget)
        {
            if (currentTarget != null) currentTarget.SetLockedState(false); // Köhnəni söndür
            currentTarget = bestCandidate;
            if (currentTarget != null) currentTarget.SetLockedState(true);  // Yenini yandır
        }
    }

    // WeaponController bu funksiyanı çağırıb hədəfi götürəcək (Dəyişilmədi)
    public Target GetLockedTarget()
    {
        return currentTarget;
    }
}