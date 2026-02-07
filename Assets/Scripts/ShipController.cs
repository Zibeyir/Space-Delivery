using UnityEngine;

public class ShipController : MonoBehaviour
{
    [Header("Settings File")]
    public ShipSettings settings;

    [Header("References")]
    public Transform shipModel; // Vizual model (Tilt üçün)
    public Transform planePozision; // Vizual model (Tilt üçün)
    public float Distance;
    private float currentSteerInput = 0f;
    private float targetSteerInput = 0f;
    private float startTouchX;
    private bool isHolding = false;

    private float currentSpeedMultiplier = 1f;
    private float targetSpeedMultiplier = 1f;
    private float targetFOV;

    private float externalSpeedMultiplier = 1f;


    void Start()
    {
        targetFOV = settings.normalFOV;
    }

    void Update()
    {
        if (settings == null) return;

        HandleInput();
        MoveAndSteer();
        Distance = Vector3.Distance(transform.position, planePozision.position);
        if (Distance > 5000f)
        {
            Debug.Log("Uzaqlaşdın, geri dönürsən...");
            transform.position = new Vector3(planePozision.position.x,transform.position.y, planePozision.position.z);
        }
    }

    public void SetSpeedMultiplier(float value) => externalSpeedMultiplier = value;
    public float GetSpeedMultiplier() => externalSpeedMultiplier;

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isHolding = true;

            // Tullanma olmaması üçün Visual Sync
            float mouseX = Input.mousePosition.x;
            startTouchX = mouseX - (currentSteerInput * settings.dragThreshold);
            targetSteerInput = currentSteerInput;
        }
        else if (Input.GetMouseButton(0))
        {
            float mouseX = Input.mousePosition.x;
            float diffX = mouseX - startTouchX;
            targetSteerInput = Mathf.Clamp(diffX / settings.dragThreshold, -1f, 1f);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isHolding = false;
            // Barmağı buraxanda sükan düzəlir (Input 0 olur)
            // AMMA gəminin istiqaməti (Parent Rotation) qaldığı yerdə qalır!
            targetSteerInput = 0f;
        }
    }

    void MoveAndSteer()
    {
        // 1. INPUT SMOOTHING
        float smoothSpeed = isHolding ? 10f : settings.centeringSpeed;
        currentSteerInput = Mathf.Lerp(currentSteerInput, targetSteerInput, Time.deltaTime * smoothSpeed);

        // 2. PARENT ROTASİYASI (ƏSAS MƏNTİQ)
        // Biz inputa görə Ana Obyekti (Parent) fırladırıq.
        // Input varsa, gəmi dönməyə davam edir. Input yoxdursa, dönmə dayanır (amma olduğu bucaqda qalır).
        // settings.steeringSpeed burada "Dönmə Sürəti" rolunu oynayır.
        float turnAmount = currentSteerInput * settings.steeringSpeed * Time.deltaTime;
        transform.Rotate(0, turnAmount, 0);

        float finalSpeed = settings.forwardSpeed * externalSpeedMultiplier;
        // 3. HƏRƏKƏT
        // Parent döndüyü üçün, "Forward" artıq diaqonaldir.
        // Gəmi burnu hara baxırsa, ora da gedir.
        transform.Translate(Vector3.forward * finalSpeed * Time.deltaTime);

        // 4. CHILD ROTASİYASI (VİZUAL TILT)
        // Bu sadəcə "Bank Angle" (yana yatmaq) effekti üçündür.
        // Barmağı buraxanda bu 0-a qayıdır (dikəlir).
        if (shipModel != null)
        {
            // Tilt (Z oxu) inputa bağlıdır
            float targetTilt = -currentSteerInput * settings.tiltAmount;

            // Yaw (Y oxu) - Modelin öz içində dönməsinə ehtiyac yoxdur, 
            // çünki PARENT artıq dönüb. Ona görə burda Yaw = 0 qoyuruq.
            Quaternion targetRot = Quaternion.Euler(0, 0, targetTilt);

            shipModel.localRotation = Quaternion.Lerp(shipModel.localRotation, targetRot, settings.tiltSpeed * Time.deltaTime);
        }

        // 5. MÖVQE LİMİTİ (X)
        // Gəmi çox uzağa uçub getməsin (İstəsən bunu silə bilərsən ki, sərbəst olsun)
        Vector3 pos = transform.position;
        //pos.x = Mathf.Clamp(pos.x, -settings.maxX, settings.maxX);

        // Sonsuz yol sistemi
        //if (pos.z > 5000) pos = new Vector3(pos.x, pos.y, 0);

        transform.position = pos;
    }
}