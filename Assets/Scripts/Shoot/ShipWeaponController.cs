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
        // Button varsa qoş
        if (fireButton != null)
            fireButton.onClick.AddListener(FireWeapon);
    }

    void Update()
    {
        // Klaviatura ilə test üçün (Space)
        if (Input.GetKeyDown(KeyCode.Space)) FireWeapon();
    }

    public void FireWeapon()
    {
        Target lockedTarget = detector.GetLockedTarget();

        // 1. HƏDƏF VARSA (Ağıllı Atəş)
        if (lockedTarget != null)
        {
            GameObject prefabToSpawn = null;

            // Hədəfin tipinə görə raket seçirik
            if (lockedTarget.targetType == TargetType.Enemy)
                prefabToSpawn = missilePrefab;
            else if (lockedTarget.targetType == TargetType.DeliveryZone)
                prefabToSpawn = packagePrefab;

            if (prefabToSpawn != null)
            {
                GameObject proj = Instantiate(prefabToSpawn, firePoint.position, firePoint.rotation);
                HomingProjectile script = proj.GetComponent<HomingProjectile>();

                // Raketə konkret hədəfi veririk
                script.Initialize(lockedTarget.transform, lockedTarget.targetType, settings);
            }
        }
        // 2. HƏDƏF YOXDURSA (Dumb Fire / Kor Atəş) - YENİ HİSSƏ
        else
        {
            // Hədəf yoxdursa, avtomatik "Missile" (Raket) atırıq (Default silah)
            // Çünki boşluğa Package atmaq mənasızdır, amma raket atmaq olar.
            GameObject proj = Instantiate(missilePrefab, firePoint.position, firePoint.rotation);
            HomingProjectile script = proj.GetComponent<HomingProjectile>();

            // initialize funksiyasına hədəf yerinə 'null' göndəririk.
            // Bu zaman raket düz uçub partlayacaq.
            script.Initialize(null, TargetType.Enemy, settings);
        }
    }
}