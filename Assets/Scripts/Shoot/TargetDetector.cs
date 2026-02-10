using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 100f; // Nə qədər uzağı görür?
    [SerializeField] private float detectionAngle = 20f;  // "Rough" dəqiqlik (böyük rəqəm = daha asan kilidlənmə)
    [SerializeField] private LayerMask targetLayer;       // Hədəflərin Layer-i

    [Header("Dependencies")]
    public ShipSettings settings; // Bura Settings faylını at

    private Target currentTarget;

    void Update()
    {
        FindBestTarget();
    }

    // Ən yaxşı hədəfi tapmaq üçün riyazi hesablama
    private void FindBestTarget()
    {
        if (settings == null) return;
        Collider[] hits = Physics.OverlapSphere(transform.position, settings.detectionRange, targetLayer);
        Target bestCandidate = null;
        float bestAngle = settings.detectionAngle; // Ən azı bu bucaqda olmalıdır

        foreach (var hit in hits)
        {
            Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;
            // Dot Product: İki vektor arasındakı bucağı tapır
            float angle = Vector3.Angle(transform.forward, directionToTarget);

            // Əgər hədəf "Detection Cone" içindədirsə və daha mərkəzdədirsə
            if (angle < bestAngle)
            {
                Target targetScript = hit.GetComponent<Target>();
                if (targetScript != null)
                {
                    bestCandidate = targetScript;
                    bestAngle = angle;
                }
            }
        }

        // Hədəf dəyişibsə yenilə
        if (bestCandidate != currentTarget)
        {
            if (currentTarget != null) currentTarget.SetLockedState(false); // Köhnəni söndür
            currentTarget = bestCandidate;
            if (currentTarget != null) currentTarget.SetLockedState(true);  // Yenini yandır
        }
    }

    // WeaponController bu funksiyanı çağırıb hədəfi götürəcək
    public Target GetLockedTarget()
    {
        return currentTarget;
    }
}