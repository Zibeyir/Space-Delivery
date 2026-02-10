using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 20f;
    public float turnSpeed = 5f;
    public float spiralSpeed = 10f; // Spiral fırlanma sürəti
    public float spiralRadius = 0.5f; // Spiralın genişliyi

    [Header("Visuals")]
    public Transform visualModel; // Raketin qrafik modeli (Child object)

    private Transform target;
    private TargetType myType;

    public void Initialize(Transform newTarget, TargetType type, ShipSettings settings)
    {
        target = newTarget;
        myType = type;

        // Ayarları tətbiq edirik
        this.speed = settings.missileSpeed;
        this.turnSpeed = settings.missileTurnSpeed;
        this.spiralSpeed = settings.missileSpiralSpeed;
        this.spiralRadius = settings.missileSpiralRadius;

        //Destroy(gameObject, settings.missileLifeTime);
    }

    void Update()
    {
        // 1. Əgər hədəf yoxdursa, raket özünü məhv etsin (Bouncing problemini həll edir)
        if (target == null)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            Destroy(gameObject, 2); // 0.5 saniyəyə yox olsun
            return;
        }

        // --- HESABLAMALAR ---
        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        float moveDistance = speed * Time.deltaTime;

        // --- ORBIT FIX 1: DYNAMIC TURN SPEED ---
        // Əgər hədəfə 15 metrdən az qalıbsa, dönmə sürətini 5 qat artır!
        float currentTurnSpeed = turnSpeed;
        if (distanceToTarget < 30f)
        {
            currentTurnSpeed = turnSpeed * 5f;
        }

        // --- ORBIT FIX 2: HIT RADIUS ARTIRILDI ---
        // Əvvəl 3f idi, indi 5f etdik. Və ya əgər bu kadrda içindən keçəcəksə (Predictive).
        if (distanceToTarget <= moveDistance || distanceToTarget < 7f)
        {
            HitTarget();
            return;
        }

        // --- HƏRƏKƏT KODLARI ---

        // Hədəfə doğru dönmə (Yeni currentTurnSpeed ilə)
        Vector3 direction = (target.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * currentTurnSpeed);
        }

        // İrəli hərəkət
        transform.Translate(Vector3.forward * moveDistance);

        // Spiral Vizual Effekt
        if (visualModel != null)
        {
            float x = Mathf.Cos(Time.time * spiralSpeed) * spiralRadius;
            float y = Mathf.Sin(Time.time * spiralSpeed) * spiralRadius;
            visualModel.localPosition = new Vector3(x, y, 0);
        }
    }

    void HitTarget()
    {
        //Destroy(this.gameObject);
        Target targetScript = target.GetComponent<Target>();
        target = null;

        if (targetScript != null && targetScript.targetType == myType)
        {
            targetScript.OnHit(gameObject);
        }
        // Raket özünü yox edir
        //Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if(GameManager.Instance) GameManager.Instance.InstantiateParticle(transform.position, myType);

    }
}