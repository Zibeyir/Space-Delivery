using UnityEngine;

public class ShipEffects : MonoBehaviour
{
    [Header("Dependencies")]
    public ShipController controller;
    public Camera mainCamera;
    public ShipSettings settings;

    private float targetFOV;
    private float targetSpeedMultiplier = 1f;

    void Start()
    {
        if (settings != null) targetFOV = settings.normalFOV;
    }

    void Update()
    {
        if (settings == null || mainCamera == null || controller == null) return;

        // Yumşaq keçidlər (Senior Approach)
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * settings.fovTransitionSpeed);

        // Controller-ə yeni sürət rəqəmini göndəririk
        float currentMult = Mathf.Lerp(controller.GetSpeedMultiplier(), targetSpeedMultiplier, Time.deltaTime * settings.fovTransitionSpeed);
        controller.SetSpeedMultiplier(currentMult);
    }

    public void ActivateBoost()
    {
        targetFOV = settings.boostFOV;
        targetSpeedMultiplier = settings.boostMultiplier;
    }

    public void ActivateAirbrake()
    {
        targetFOV = settings.airbrakeFOV;
        targetSpeedMultiplier = settings.airbrakeMultiplier;
    }

    public void DeactivateAll()
    {
        targetFOV = settings.normalFOV;
        targetSpeedMultiplier = 1f;
    }
}