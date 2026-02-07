using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugUIManager : MonoBehaviour
{
    [Header("Settings File")]
    public ShipSettings settings;
    public GameObject mainSettingsPanel; // Ana panel (Toggle ilə açılıb-bağlanan)

    [Header("Sub-Panels")]
    public GameObject movePanel;
    public GameObject boostPanel;

    [Header("Panel Switch Buttons")]
    public Button btnShowMove;
    public Button btnShowBoost;

    [Header("1. Move Settings Sliders")]
    public Slider forwardSpeedSlider;
    public TextMeshProUGUI forwardSpeedText;
    public Slider steerSpeedSlider;
    public TextMeshProUGUI steerSpeedText;
    public Slider dragThresholdSlider;
    public TextMeshProUGUI dragThresholdText;
    public Slider centeringSpeedSlider;
    public TextMeshProUGUI centeringSpeedText;
    public Slider maxXSlider;
    public TextMeshProUGUI maxXText;
    public Slider tiltAmountSlider;
    public TextMeshProUGUI tiltAmountText;
    public Slider tiltSpeedSlider;
    public TextMeshProUGUI tiltSpeedText;
    public Slider yawAmountSlider;
    public TextMeshProUGUI yawAmountText;

    [Header("2. Boost & Effect Sliders")]
    public Slider boostMultSlider;
    public TextMeshProUGUI boostMultText;
    public Slider airbrakeMultSlider;
    public TextMeshProUGUI airbrakeMultText;
    public Slider fovSpeedSlider;
    public TextMeshProUGUI fovSpeedText;

    [Header("FOV Settings")]
    public Slider normalFovSlider;
    public TextMeshProUGUI normalFovText;
    public Slider boostFovSlider;
    public TextMeshProUGUI boostFovText;
    public Slider airbrakeFovSlider;
    public TextMeshProUGUI airbrakeFovText;

    [Header("Scale Settings")]
    public Slider normalScaleSlider;
    public TextMeshProUGUI normalScaleText;
    public Slider boostScaleSlider;
    public TextMeshProUGUI boostScaleText;
    public Slider airbrakeScaleSlider;
    public TextMeshProUGUI airbrakeScaleText;

    [Header("Global Controls")]
    public Button saveButton;
    public Button resetButton;

    // Yaddaş üçün açar sözlər (Keys)
    private const string KEY_FWD = "FwdSpeed";
    private const string KEY_STR = "StrSpeed";
    private const string KEY_DRG = "DragThresh";
    private const string KEY_CNT = "CenterSpeed";
    private const string KEY_MAX = "MaxX";
    private const string KEY_TLT = "TiltAmt";
    private const string KEY_TSP = "TiltSpd";
    private const string KEY_YAT = "YawAmt";
    // Boost Keys
    private const string KEY_B_MLT = "BoostMult";
    private const string KEY_A_MLT = "AirbrakeMult";
    private const string KEY_FOV_S = "FovSpeed";
    private const string KEY_FOV_N = "FovNormal";
    private const string KEY_FOV_B = "FovBoost";
    private const string KEY_FOV_A = "FovAir";
    private const string KEY_SC_N = "ScaleNorm";
    private const string KEY_SC_B = "ScaleBoost";
    private const string KEY_SC_A = "ScaleAir";

    // Orijinal backup dəyərləri
    private struct Defaults
    {
        public float fwd, str, drg, cnt, maxx, tlt, tsp, yaw;
        public float b_mlt, a_mlt, fov_s, fov_n, fov_b, fov_a;
        public float sc_n, sc_b, sc_a;
    }
    private Defaults def;

    void Start()
    {
        if (settings == null) return;

        SaveOriginalDefaults();
        mainSettingsPanel.SetActive(false);
        LoadSettingsFromMemory();

        // Panellərarası keçid düymələri
        btnShowMove.onClick.AddListener(() => SwitchPanel(true));
        btnShowBoost.onClick.AddListener(() => SwitchPanel(false));

        // 1. Move Sliders Setup
        SetupSlider(forwardSpeedSlider, forwardSpeedText, settings.forwardSpeed, 5f, 150f, (v) => settings.forwardSpeed = v);
        SetupSlider(steerSpeedSlider, steerSpeedText, settings.steeringSpeed, 1f, 150f, (v) => settings.steeringSpeed = v);
        SetupSlider(dragThresholdSlider, dragThresholdText, settings.dragThreshold, 1f, 600f, (v) => settings.dragThreshold = v);
        SetupSlider(centeringSpeedSlider, centeringSpeedText, settings.centeringSpeed, 0.1f, 10f, (v) => settings.centeringSpeed = v);
        SetupSlider(maxXSlider, maxXText, settings.maxX, 1f, 1000f, (v) => settings.maxX = v);
        SetupSlider(tiltAmountSlider, tiltAmountText, settings.tiltAmount, 0f, 150f, (v) => settings.tiltAmount = v);
        SetupSlider(tiltSpeedSlider, tiltSpeedText, settings.tiltSpeed, 1f, 100f, (v) => settings.tiltSpeed = v);
        SetupSlider(yawAmountSlider, yawAmountText, settings.yawAmount, 0f, 100f, (v) => settings.yawAmount = v);

        // 2. Boost & Effects Sliders Setup
        SetupSlider(boostMultSlider, boostMultText, settings.boostMultiplier, 1f, 10f, (v) => settings.boostMultiplier = v);
        SetupSlider(airbrakeMultSlider, airbrakeMultText, settings.airbrakeMultiplier, 0.1f, 0.9f, (v) => settings.airbrakeMultiplier = v);
        SetupSlider(fovSpeedSlider, fovSpeedText, settings.fovTransitionSpeed, 1f, 20f, (v) => settings.fovTransitionSpeed = v);

        SetupSlider(normalFovSlider, normalFovText, settings.normalFOV, 30f, 100f, (v) => settings.normalFOV = v);
        SetupSlider(boostFovSlider, boostFovText, settings.boostFOV, 30f, 120f, (v) => settings.boostFOV = v);
        SetupSlider(airbrakeFovSlider, airbrakeFovText, settings.airbrakeFOV, 20f, 100f, (v) => settings.airbrakeFOV = v);

        SetupSlider(normalScaleSlider, normalScaleText, settings.normalScale, 0.5f, 2f, (v) => settings.normalScale = v);
        SetupSlider(boostScaleSlider, boostScaleText, settings.boostScale, 0.5f, 2f, (v) => settings.boostScale = v);
        SetupSlider(airbrakeScaleSlider, airbrakeScaleText, settings.airbrakeScale, 0.5f, 2f, (v) => settings.airbrakeScale = v);

        saveButton.onClick.AddListener(SaveAllSettingsToMemory);
        resetButton.onClick.AddListener(ResetAllSettings);

        SwitchPanel(true); // Default olaraq hərəkət panelini göstər
    }

    public void SwitchPanel(bool showMove)
    {
        movePanel.SetActive(showMove);
        boostPanel.SetActive(!showMove);

        // Düymələrin rəngini dəyişmək olar (Vizual geribildirim)
        btnShowMove.image.color = showMove ? Color.green : Color.white;
        btnShowBoost.image.color = !showMove ? Color.green : Color.white;
    }

    void LoadSettingsFromMemory()
    {
        if (!PlayerPrefs.HasKey(KEY_FWD)) return;

        settings.forwardSpeed = PlayerPrefs.GetFloat(KEY_FWD);
        settings.steeringSpeed = PlayerPrefs.GetFloat(KEY_STR);
        settings.dragThreshold = PlayerPrefs.GetFloat(KEY_DRG);
        settings.centeringSpeed = PlayerPrefs.GetFloat(KEY_CNT);
        settings.maxX = PlayerPrefs.GetFloat(KEY_MAX);
        settings.tiltAmount = PlayerPrefs.GetFloat(KEY_TLT);
        settings.tiltSpeed = PlayerPrefs.GetFloat(KEY_TSP);
        settings.yawAmount = PlayerPrefs.GetFloat(KEY_YAT);

        settings.boostMultiplier = PlayerPrefs.GetFloat(KEY_B_MLT);
        settings.airbrakeMultiplier = PlayerPrefs.GetFloat(KEY_A_MLT);
        settings.fovTransitionSpeed = PlayerPrefs.GetFloat(KEY_FOV_S);
        settings.normalFOV = PlayerPrefs.GetFloat(KEY_FOV_N);
        settings.boostFOV = PlayerPrefs.GetFloat(KEY_FOV_B);
        settings.airbrakeFOV = PlayerPrefs.GetFloat(KEY_FOV_A);
        settings.normalScale = PlayerPrefs.GetFloat(KEY_SC_N);
        settings.boostScale = PlayerPrefs.GetFloat(KEY_SC_B);
        settings.airbrakeScale = PlayerPrefs.GetFloat(KEY_SC_A);
    }

    public void SaveAllSettingsToMemory()
    {
        PlayerPrefs.SetFloat(KEY_FWD, settings.forwardSpeed);
        PlayerPrefs.SetFloat(KEY_STR, settings.steeringSpeed);
        PlayerPrefs.SetFloat(KEY_DRG, settings.dragThreshold);
        PlayerPrefs.SetFloat(KEY_CNT, settings.centeringSpeed);
        PlayerPrefs.SetFloat(KEY_MAX, settings.maxX);
        PlayerPrefs.SetFloat(KEY_TLT, settings.tiltAmount);
        PlayerPrefs.SetFloat(KEY_TSP, settings.tiltSpeed);
        PlayerPrefs.SetFloat(KEY_YAT, settings.yawAmount);

        PlayerPrefs.SetFloat(KEY_B_MLT, settings.boostMultiplier);
        PlayerPrefs.SetFloat(KEY_A_MLT, settings.airbrakeMultiplier);
        PlayerPrefs.SetFloat(KEY_FOV_S, settings.fovTransitionSpeed);
        PlayerPrefs.SetFloat(KEY_FOV_N, settings.normalFOV);
        PlayerPrefs.SetFloat(KEY_FOV_B, settings.boostFOV);
        PlayerPrefs.SetFloat(KEY_FOV_A, settings.airbrakeFOV);
        PlayerPrefs.SetFloat(KEY_SC_N, settings.normalScale);
        PlayerPrefs.SetFloat(KEY_SC_B, settings.boostScale);
        PlayerPrefs.SetFloat(KEY_SC_A, settings.airbrakeScale);

        PlayerPrefs.Save();
    }

    void SetupSlider(Slider slider, TextMeshProUGUI label, float current, float min, float max, System.Action<float> onVal)
    {
        if (slider == null) return;
        slider.onValueChanged.RemoveAllListeners();
        slider.minValue = min; slider.maxValue = max; slider.value = current;
        UpdateLabel(label, current);
        slider.onValueChanged.AddListener((v) => { onVal(v); UpdateLabel(label, v); });
    }

    void UpdateLabel(TextMeshProUGUI label, float v)
    {
        if (label != null) label.text = v >= 10 ? v.ToString("0") : v.ToString("0.0");
    }

    void SaveOriginalDefaults()
    {
        def.fwd = settings.forwardSpeed; def.str = settings.steeringSpeed;
        def.drg = settings.dragThreshold; def.cnt = settings.centeringSpeed;
        def.maxx = settings.maxX; def.tlt = settings.tiltAmount;
        def.tsp = settings.tiltSpeed; def.yaw = settings.yawAmount;
        def.b_mlt = settings.boostMultiplier; def.a_mlt = settings.airbrakeMultiplier;
        def.fov_s = settings.fovTransitionSpeed; def.fov_n = settings.normalFOV;
        def.fov_b = settings.boostFOV; def.fov_a = settings.airbrakeFOV;
        def.sc_n = settings.normalScale; def.sc_b = settings.boostScale; def.sc_a = settings.airbrakeScale;
    }

    public void ResetAllSettings()
    {
        PlayerPrefs.DeleteAll();
        settings.forwardSpeed = def.fwd; settings.steeringSpeed = def.str;
        settings.dragThreshold = def.drg; settings.centeringSpeed = def.cnt;
        settings.maxX = def.maxx; settings.tiltAmount = def.tlt;
        settings.tiltSpeed = def.tsp; settings.yawAmount = def.yaw;
        settings.boostMultiplier = def.b_mlt; settings.airbrakeMultiplier = def.a_mlt;
        settings.fovTransitionSpeed = def.fov_s; settings.normalFOV = def.fov_n;
        settings.boostFOV = def.fov_b; settings.airbrakeFOV = def.fov_a;
        settings.normalScale = def.sc_n; settings.boostScale = def.sc_b; settings.airbrakeScale = def.sc_a;
        Start(); // Re-initialize sliders
    }

    public void ToggleSettingsVisibility()
    {
        if (mainSettingsPanel) mainSettingsPanel.SetActive(!mainSettingsPanel.activeSelf);
        Time.timeScale = mainSettingsPanel.activeSelf ? 0f : 1f;
    }
}