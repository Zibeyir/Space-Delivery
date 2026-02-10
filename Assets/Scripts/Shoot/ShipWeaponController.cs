using UnityEngine;
using UnityEngine.UI;

public class ShipWeaponController : MonoBehaviour
{
    [Header("References")]
    public TargetDetector detector;
    public Transform firePoint; // Raketin çıxacağı yer

    [Header("Prefabs")]
    public GameObject missilePrefab; // Qırmızı (Düşmən üçün)
    public GameObject packagePrefab; // Yaşıl (Çatdırılma üçün)

    [Header("UI")]
    public Button fireButton; // UI-dakı atəş düyməsi

    public ShipSettings settings; // Settings faylını bura at

    void Start()
    {
        //if (fireButton != null)
        //    fireButton.onClick.AddListener(FireWeapon);
    }

    void Update()
    {
        // Klaviatura ilə test üçün (Space)
        if (Input.GetKeyDown(KeyCode.Space)) FireWeapon();
    }

    public void FireWeapon()
    {
        Target lockedTarget = detector.GetLockedTarget();

        if (lockedTarget != null)
        {
            GameObject prefabToSpawn = null;

            // Hədəfin tipinə görə uyğun raket seçirik
            if (lockedTarget.targetType == TargetType.Enemy)
                prefabToSpawn = missilePrefab;
            else if (lockedTarget.targetType == TargetType.DeliveryZone)
                prefabToSpawn = packagePrefab;

            if (prefabToSpawn != null)
            {
                GameObject proj = Instantiate(prefabToSpawn, firePoint.position, firePoint.rotation);
                HomingProjectile script = proj.GetComponent<HomingProjectile>();

                // YENİLİK: Settings məlumatlarını raketə göndəririk
                script.Initialize(lockedTarget.transform, lockedTarget.targetType, settings);
            }
        }
        else
        {
            Debug.Log("No target locked!");
        }
    }
}