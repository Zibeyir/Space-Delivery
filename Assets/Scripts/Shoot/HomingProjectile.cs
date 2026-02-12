using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 20f;
    public float turnSpeed = 5f;
    public float spiralSpeed = 10f;
    public float spiralRadius = 0.5f;

    [Header("Visuals")]
    public Transform visualModel;

    private Transform target;
    private TargetType myType;

    public void Initialize(Transform newTarget, TargetType type, ShipSettings settings)
    {
        target = newTarget;
        myType = type;

        this.speed = settings.missileSpeed;
        this.turnSpeed = settings.missileTurnSpeed;
        this.spiralSpeed = settings.missileSpiralSpeed;
        this.spiralRadius = settings.missileSpiralRadius;

        // Əgər başlanğıcdan hədəf yoxdursa (Kor atış), 2 saniyə sonra özünü yox etsin
        if (target == null)
        {
            Destroy(gameObject, 2f);
        }
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;

        // --- 1. SPIRAL VİZUAL EFFEKT (HƏMİŞƏ İŞLƏSİN) ---
        // Bunu ən yuxarı qoyduq ki, target null olsa belə fırlansın
        if (visualModel != null)
        {
            float x = Mathf.Cos(Time.time * spiralSpeed) * spiralRadius;
            float y = Mathf.Sin(Time.time * spiralSpeed) * spiralRadius;
            visualModel.localPosition = new Vector3(x, y, 0);
        }

        // --- 2. HƏDƏF YOXDURSA (DÜZ UÇSUN) ---
        if (target == null)
        {
            // Sadəcə irəli uçur (sanki sonsuzluqda bir hədəf var)
            transform.Translate(Vector3.forward * moveDistance);
            Destroy(gameObject, 2f);

            // Burda Destroy yazmağa ehtiyac yoxdur, Initialize-da yazdıq.
            // Əgər hədəf yolda ölübsə, raket düz gedib yox olacaq.
            // (Mid-air explosion üçün əlavə timer yaza bilərik, amma indilik sadə qalsın)
            return;
        }

        // --- 3. HƏDƏF VARSA (HOMING) ---

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        // --- ORBIT FIX 1: DYNAMIC TURN SPEED ---
        float currentTurnSpeed = turnSpeed;
        if (distanceToTarget < 30f)
        {
            currentTurnSpeed = turnSpeed * 5f;
        }

        // --- ORBIT FIX 2: HIT RADIUS ---
        if (distanceToTarget <= moveDistance || distanceToTarget < 7f)
        {
            HitTarget();
            return;
        }

        // --- HƏRƏKƏT KODLARI ---
        Vector3 direction = (target.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * currentTurnSpeed);
        }

        transform.Translate(Vector3.forward * moveDistance);
    }

    void HitTarget()
    {
        if (target != null)
        {
            Target targetScript = target.GetComponent<Target>();
            // target = null; // Bunu sildim ki, reference itməsin (OnHit üçün lazımdır)

            if (targetScript != null && targetScript.targetType == myType)
            {
                targetScript.OnHit(gameObject);
            }
        }

        // Raket dəyən kimi dərhal yox olsun (partlayış effektini OnDestroy çağıracaq)
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance) GameManager.Instance.InstantiateParticle(transform.position, myType);
    }
}