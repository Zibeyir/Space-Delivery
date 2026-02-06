using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugUIManager : MonoBehaviour
{
    [Header("Settings File")]
    public ShipSettings settings;
    public GameObject settingsPanel;

    [Header("1. Forward Movement")]
    public Slider forwardSpeedSlider;
    public TextMeshProUGUI forwardSpeedText;

    [Header("2. Steering (Sürüşdürmə)")]
    public Slider steerSpeedSlider;
    public TextMeshProUGUI steerSpeedText;

    public Slider dragThresholdSlider; // Bu 300 olan (Pixel)
    public TextMeshProUGUI dragThresholdText;

    public Slider centeringSpeedSlider; // Bu 0.1 olan (Kiçik)
    public TextMeshProUGUI centeringSpeedText;

    public Slider maxXSlider;
    public TextMeshProUGUI maxXText;

    [Header("3. Banking (Əyilmə)")]
    public Slider tiltAmountSlider;
    public TextMeshProUGUI tiltAmountText;

    public Slider tiltSpeedSlider;
    public TextMeshProUGUI tiltSpeedText;
    public Slider yawAmountSlider;
    public TextMeshProUGUI yawAmountText;

    [Header("Boost/Airbrake Sliders")]
    public Slider boostMultiplierSlider;
    public Slider airbrakeMultiplierSlider;

    [Header("Buttons")]
    public Button saveButton;  // Yeni Save düyməsi
    public Button resetButton; // Reset düyməsi

    // Yaddaş üçün açar sözlər
    private const string KEY_FWD = "FwdSpeed";
    private const string KEY_STR = "StrSpeed";
    private const string KEY_DRG = "DragThresh";
    private const string KEY_CNT = "CenterSpeed";
    private const string KEY_MAX = "MaxX";
    private const string KEY_TLT = "TiltAmt";
    private const string KEY_TSP = "TiltSpd";
    private const string KEY_YAT = "YawAmount";

    // Orijinal dəyərlər (Reset üçün backup)
    private float def_ForwardSpeed;
    private float def_SteeringSpeed;
    private float def_DragThreshold;
    private float def_CenteringSpeed;
    private float def_MaxX;
    private float def_TiltAmount;
    private float def_TiltSpeed;
    private float def_YawAmount;


    void Start()
    {
        if (settings == null) return;

        // 1. Reset üçün indiki (ScriptableObject-dəki) dəyərləri yadda saxlayırıq (Backup)
        SaveOriginalDefaults();
        settingsPanel.gameObject.SetActive(false); // Paneli başlanğıcda gizlə
        // 2. Yaddaşın Yüklənməsi (Load Logic)
        // Əgər telefonda əvvəldən save varsa, onu ScriptableObject-ə yükləyirik.
        // Yoxdursa (boşdursa), ScriptableObject-ə dəymirik (öz dəyərləri qalır).
        LoadSettingsFromMemory();

        // 3. Sliderləri qururuq
        SetupSlider(forwardSpeedSlider, forwardSpeedText, settings.forwardSpeed, 5f, 100f, (v) => settings.forwardSpeed = v);
        SetupSlider(steerSpeedSlider, steerSpeedText, settings.steeringSpeed, 1f, 150f, (v) => settings.steeringSpeed = v);
        SetupSlider(dragThresholdSlider, dragThresholdText, settings.dragThreshold, 1f, 500f, (v) => settings.dragThreshold = v);
        SetupSlider(centeringSpeedSlider, centeringSpeedText, settings.centeringSpeed, 0.1f, 10f, (v) => settings.centeringSpeed = v);
        SetupSlider(maxXSlider, maxXText, settings.maxX, 1f, 1000f, (v) => settings.maxX = v);
        SetupSlider(tiltAmountSlider, tiltAmountText, settings.tiltAmount, 0f, 150f, (v) => settings.tiltAmount = v);
        SetupSlider(tiltSpeedSlider, tiltSpeedText, settings.tiltSpeed, 1f, 100f, (v) => settings.tiltSpeed = v);
        SetupSlider(yawAmountSlider, yawAmountText, settings.yawAmount, 1f, 100f, (v) => settings.yawAmount = v);

        // 4. Düymələrin funksiyaları
        if (saveButton != null)
            saveButton.onClick.AddListener(SaveAllSettingsToMemory); // Save basanda yaddaşa yazsın

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetAllSettings); // Reset basanda sıfırlasın
    }

    // --- YENİ YÜKLƏMƏ MƏNTİQİ ---
    void LoadSettingsFromMemory()
    {
        // Yoxlayırıq: Əgər heç olmasa bir dənə açar söz (Key) varsa, deməli əvvəl save olunub.
        if (PlayerPrefs.HasKey(KEY_FWD))
        {
            // Yaddaş doludur -> Yaddaşdakını Settings faylına yaz
            settings.forwardSpeed = PlayerPrefs.GetFloat(KEY_FWD);
            settings.steeringSpeed = PlayerPrefs.GetFloat(KEY_STR);
            settings.dragThreshold = PlayerPrefs.GetFloat(KEY_DRG);
            settings.centeringSpeed = PlayerPrefs.GetFloat(KEY_CNT);
            settings.maxX = PlayerPrefs.GetFloat(KEY_MAX);
            settings.tiltAmount = PlayerPrefs.GetFloat(KEY_TLT);
            settings.tiltSpeed = PlayerPrefs.GetFloat(KEY_TSP);
            settings.yawAmount = PlayerPrefs.GetFloat(KEY_YAT);

            Debug.Log("Ayarlar telefondan yükləndi!");
        }
        else
        {
            // Yaddaş boşdur -> Heç nə etmə. Settings faylındakı rəqəmlər nədirsə o da qalsın.
            Debug.Log("Yaddaş boşdur. Default dəyərlər istifadə olunur.");
        }
    }

    // --- YENİ SAVE MƏNTİQİ (Button üçün) ---
    public void SaveAllSettingsToMemory()
    {
        // Hazırda ShipSettings-də nə varsa hamısını telefona yaz
        PlayerPrefs.SetFloat(KEY_FWD, settings.forwardSpeed);
        PlayerPrefs.SetFloat(KEY_STR, settings.steeringSpeed);
        PlayerPrefs.SetFloat(KEY_DRG, settings.dragThreshold);
        PlayerPrefs.SetFloat(KEY_CNT, settings.centeringSpeed);
        PlayerPrefs.SetFloat(KEY_MAX, settings.maxX);
        PlayerPrefs.SetFloat(KEY_TLT, settings.tiltAmount);
        PlayerPrefs.SetFloat(KEY_TSP, settings.tiltSpeed);
        PlayerPrefs.SetFloat(KEY_YAT, settings.yawAmount);

        PlayerPrefs.Save(); // Diskə təsdiqlə
        Debug.Log("Ayarlar yaddaşa yazıldı!");
    }

    void SetupSlider(Slider slider, TextMeshProUGUI label, float currentValue, float minVal, float maxVal, System.Action<float> onValueChanged)
    {
        if (slider == null) return;

        slider.onValueChanged.RemoveAllListeners();
        slider.minValue = minVal;
        slider.maxValue = maxVal;
        slider.value = currentValue;

        UpdateLabel(label, currentValue);

        // Slider dəyişəndə sadəcə oyunu dəyişirik, SAVE ETMİRİK!
        slider.onValueChanged.AddListener((v) =>
        {
            onValueChanged(v);      // Settings faylını yenilə (Real-time effekt üçün)
            UpdateLabel(label, v);  // Ekranda yazını yenilə
        });
    }

    void UpdateLabel(TextMeshProUGUI label, float value)
    {
        if (label == null) return;
        label.text = value >= 10 ? value.ToString("0") : value.ToString("0.0");
    }

    void SaveOriginalDefaults()
    {
        def_ForwardSpeed = settings.forwardSpeed;
        def_SteeringSpeed = settings.steeringSpeed;
        def_DragThreshold = settings.dragThreshold;
        def_CenteringSpeed = settings.centeringSpeed;
        def_MaxX = settings.maxX;
        def_TiltAmount = settings.tiltAmount;
        def_TiltSpeed = settings.tiltSpeed;
        def_YawAmount = settings.yawAmount;
    }

    public void ResetAllSettings()
    {
        // Yaddaşı təmizlə
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // Settings faylını orijinala qaytar
        settings.forwardSpeed = def_ForwardSpeed;
        settings.steeringSpeed = def_SteeringSpeed;
        settings.dragThreshold = def_DragThreshold;
        settings.centeringSpeed = def_CenteringSpeed;
        settings.maxX = def_MaxX;
        settings.tiltAmount = def_TiltAmount;
        settings.tiltSpeed = def_TiltSpeed;
        settings.yawAmount = def_YawAmount;

        // Sliderləri vizual olaraq yenilə (Force Update)
        if (forwardSpeedSlider) forwardSpeedSlider.value = def_ForwardSpeed;
        if (steerSpeedSlider) steerSpeedSlider.value = def_SteeringSpeed;
        if (dragThresholdSlider) dragThresholdSlider.value = def_DragThreshold;
        if (centeringSpeedSlider) centeringSpeedSlider.value = def_CenteringSpeed;
        if (maxXSlider) maxXSlider.value = def_MaxX;
        if (tiltAmountSlider) tiltAmountSlider.value = def_TiltAmount;
        if (tiltSpeedSlider) tiltSpeedSlider.value = def_TiltSpeed;
        if (yawAmountSlider) yawAmountSlider.value = def_YawAmount;

        Debug.Log("Ayarlar sıfırlandı!");
    }

    public void ToggleSettingsVisibility()
    {
        if (settingsPanel)
            settingsPanel.gameObject.SetActive(!settingsPanel.activeSelf);
        Time.timeScale = settingsPanel.activeSelf ? 0f : 1f; // Panel açıqdırsa oyunu durdur, yoxsa davam etdir
    }
}