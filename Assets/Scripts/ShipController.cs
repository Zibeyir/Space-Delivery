using UnityEngine;

public class ShipController : MonoBehaviour
{
    [Header("Settings File")]
    public ShipSettings settings;

    [Header("Mode Selection")]
    public bool enableVertical = false;
    public bool invertY = false; // YENİ: Tərs uçuş üçün checkbox

    [Header("References")]
    public Transform shipModel;
    public Transform planePozision;
    public float Distance;

    // --- Inputs ---
    private float currentSteerInput = 0f;
    private float targetSteerInput = 0f;
    private float currentPitchInput = 0f;
    private float targetPitchInput = 0f;

    // --- Touch Logic ---
    private Vector2 startTouchPos;
    private bool isHolding = false;

    // --- Speed Control ---
    private float externalSpeedMultiplier = 1f;
    private float targetFOV;

    void Start()
    {
        if (settings != null) targetFOV = settings.normalFOV;
    }

    void Update()
    {
        if (settings == null) return;

        HandleInput();
        MoveAndSteer();
        CheckBounds();
    }

    public void SetSpeedMultiplier(float value) => externalSpeedMultiplier = value;
    public float GetSpeedMultiplier() => externalSpeedMultiplier;

    // UI Toggle üçün Vertical Mode
    public void SetVerticalMode(bool enabled)
    {
        enableVertical = enabled;
        if (!enabled)
        {
            // Rejim sönəndə inputu sıfırla ki, gəmi donub qalmasın
            targetPitchInput = 0f;
        }
    }

    // YENİ: UI Toggle üçün Inverted Mode
    public void SetInvertedMode(bool enabled)
    {
        invertY = enabled;
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isHolding = true;
            Vector2 mousePos = Input.mousePosition;

            float offsetX = currentSteerInput * settings.dragThreshold;
            float offsetY = currentPitchInput * settings.dragThreshold;

            startTouchPos = mousePos - new Vector2(offsetX, offsetY);
            targetSteerInput = currentSteerInput;
            targetPitchInput = currentPitchInput;
        }
        else if (Input.GetMouseButton(0))
        {
            Vector2 mousePos = Input.mousePosition;
            Vector2 diff = mousePos - startTouchPos;

            // Horizontal Input
            targetSteerInput = Mathf.Clamp(diff.x / settings.dragThreshold, -1f, 1f);

            // Vertical Input
            if (enableVertical)
            {
                float rawY = Mathf.Clamp(diff.y / settings.dragThreshold, -1f, 1f);

                // YENİ: Inverted Məntiq
                // Normal: Yuxarı çəkirsən (+) -> Burun qalxır
                // Inverted: Aşağı çəkirsən (-) -> Burun qalxır
                if (invertY)
                {
                    targetPitchInput = -rawY;
                }
                else
                {
                    targetPitchInput = rawY;
                }
            }
            else
            {
                targetPitchInput = 0f;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isHolding = false;
            targetSteerInput = 0f;
            targetPitchInput = 0f;
        }
    }

    void MoveAndSteer()
    {
        // 1. INPUT SMOOTHING
        float smoothSpeed = isHolding ? 10f : settings.centeringSpeed;
        currentSteerInput = Mathf.Lerp(currentSteerInput, targetSteerInput, Time.deltaTime * smoothSpeed);
        currentPitchInput = Mathf.Lerp(currentPitchInput, targetPitchInput, Time.deltaTime * smoothSpeed);

        // 2. ROTASİYA
        float turnY = currentSteerInput * settings.steeringSpeed * Time.deltaTime;
        float turnX = 0f;

        if (enableVertical)
        {
            // Vertical rejimdəyiksə, X oxu ətrafında dön (Pitch)
            // Qeyd: Unity-də mənfi X burnu yuxarı qaldırır
            turnX = -currentPitchInput * settings.steeringSpeed * Time.deltaTime;
        }

        // Space.Self (Öz oxu ətrafında) dönürük ki, Loop mümkün olsun
        transform.Rotate(turnX, turnY, 0, Space.Self);

        // 3. STABILIZASIYA (Loop Glitch Fix)
        // DİQQƏT: Bu kodu yalnız Vertical SÖNÜK olanda işlədirik!
        // Vertical aktiv olanda gəmini məcbur etmirik, sərbəst buraxırıq.
        if (!enableVertical)
        {
            Vector3 currentEuler = transform.rotation.eulerAngles;
            // Burnu (X) yavaş-yavaş düzəlt
            float nextX = Mathf.MoveTowardsAngle(currentEuler.x, 0f, Time.deltaTime * settings.centeringSpeed * 20f);
            // Roll (Z) həmişə 0 olsun
            transform.rotation = Quaternion.Euler(nextX, currentEuler.y, 0f);
        }
        else
        {
            // Vertical Rejim: Yalnız Z (Roll) oxunu düzəldirik!
            // X (Pitch) və Y (Yaw) tam sərbəst qalır.

            Vector3 currentEuler = transform.rotation.eulerAngles;

            // Roll-u (Z) yavaş-yavaş 0-a gətiririk
            float nextZ = Mathf.MoveTowardsAngle(currentEuler.z, 0f, Time.deltaTime * settings.centeringSpeed * 5f);

            transform.rotation = Quaternion.Euler(currentEuler.x, currentEuler.y, nextZ);
        }

        // 4. HƏRƏKƏT
        float finalSpeed = settings.forwardSpeed * externalSpeedMultiplier;
        transform.Translate(Vector3.forward * finalSpeed * Time.deltaTime);

        // 5. HÜNDÜRLÜK DÜZƏLTMƏSİ (Vertical Sönəndə)
        if (!enableVertical && planePozision != null)
        {
            Vector3 pos = transform.position;
            float targetHeight = 12f;
            pos.y = Mathf.Lerp(pos.y, targetHeight, Time.deltaTime * 5f);
            transform.position = pos;
        }

        // 6. VİZUAL EFEKTLƏR (CHILD MODEL)
        if (shipModel != null)
        {
            float targetBank = -currentSteerInput * settings.tiltAmount;
            // Vertical rejimdə vizual pitch-ə ehtiyac yoxdur, çünki gəmi özü dönür.
            Quaternion targetRot = Quaternion.Euler(0, 0, targetBank);
            shipModel.localRotation = Quaternion.Lerp(shipModel.localRotation, targetRot, settings.tiltSpeed * Time.deltaTime);
        }
    }

    void CheckBounds()
    {
        if (planePozision == null) return;
        Distance = Vector3.Distance(transform.position, planePozision.position);

        //if (Distance > 5000f)
        //{
        //    transform.position = planePozision.position;
        //    transform.rotation = Quaternion.identity;
        //}
    }
}