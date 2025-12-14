using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
    [Header("General Settings")]
    [Tooltip("هل يجب إيقاف الزمن عند فتح القائمة؟ (ضعه True في اللعبة، و False في القائمة الرئيسية)")]
    public bool pauseTimeOnOpen = true;

    [Header("Scene Management")]
    [Tooltip("اكتب هنا اسم مشهد القائمة الرئيسية بالضبط")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Audio Components")]
    public AudioMixer mainMixer;

    [Header("UI Components")]
    public GameObject settingsMenuPanel;
    [Tooltip("اسحب هنا اللوحة الصغيرة التي تحتوي على سؤال التأكيد وزري نعم/لا")]
    public GameObject confirmationPopupPanel;

    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    // --- مفاتيح لحفظ البيانات ---
    private const string MasterVolKey = "MasterVol";
    private const string MusicVolKey = "MusicVol";
    private const string SFXVolKey = "SFXVol";

    void Start()
    {
        if (settingsMenuPanel != null)
            settingsMenuPanel.SetActive(false);

        if (confirmationPopupPanel != null)
            confirmationPopupPanel.SetActive(false);

        // --- التعديل الجديد: تحميل القيم المحفوظة عند البدء ---
        LoadAudioSettings();
    }

    // دالة جديدة لتحميل وتطبيق الإعدادات
    private void LoadAudioSettings()
    {
        // نستخدم قيمة افتراضية 1 (صوت كامل) إذا لم تكن هناك قيمة محفوظة مسبقاً

        float masterVal = PlayerPrefs.GetFloat(MasterVolKey, 1f);
        float musicVal = PlayerPrefs.GetFloat(MusicVolKey, 1f);
        float sfxVal = PlayerPrefs.GetFloat(SFXVolKey, 1f);

        // تحديث مواقع السلايدرات لتطابق القيم المحفوظة
        if (masterSlider) masterSlider.value = masterVal;
        if (musicSlider) musicSlider.value = musicVal;
        if (sfxSlider) sfxSlider.value = sfxVal;

        // تطبيق القيم على الميكسر فوراً
        // ملاحظة: نستخدم دالة مساعدة لتجنب مشاكل الـ Logarithm مع الصفر
        SetMixerVolume(MasterVolKey, masterVal);
        SetMixerVolume(MusicVolKey, musicVal);
        SetMixerVolume(SFXVolKey, sfxVal);
    }

    // دالة مساعدة لتحويل قيمة السلايدر إلى ديسيبل بأمان
    private void SetMixerVolume(string paramName, float sliderValue)
    {
        // تجنب القيمة 0 تماماً لأن Log(0) غير معرف ويعطي خطأ
        float valueToLog = Mathf.Max(sliderValue, 0.0001f);
        float dbValue = Mathf.Log10(valueToLog) * 20;
        mainMixer.SetFloat(paramName, dbValue);
    }


    public void OpenSettingsMenu()
    {
        settingsMenuPanel.SetActive(true);
        if (confirmationPopupPanel != null) confirmationPopupPanel.SetActive(false);

        if (pauseTimeOnOpen)
        {
            Time.timeScale = 0f;
        }
    }

    public void CloseSettingsMenu()
    {
        settingsMenuPanel.SetActive(false);
        if (confirmationPopupPanel != null) confirmationPopupPanel.SetActive(false);

        if (pauseTimeOnOpen)
        {
            Time.timeScale = 1f;
        }
    }

    // ... دوال التأكيد (ShowConfirmationPopup وغيرها) تبقى كما هي ...
    public void ShowConfirmationPopup() { if (confirmationPopupPanel != null) confirmationPopupPanel.SetActive(true); }
    public void HideConfirmationPopup() { if (confirmationPopupPanel != null) confirmationPopupPanel.SetActive(false); }
    public void ConfirmQuitToMenu() { Time.timeScale = 1f; SceneManager.LoadScene(mainMenuSceneName); }


    // --- تعديل دوال السلايدرات لحفظ القيم ---

    public void SetMasterVolume(float sliderValue)
    {
        SetMixerVolume(MasterVolKey, sliderValue);
        // حفظ القيمة الجديدة
        PlayerPrefs.SetFloat(MasterVolKey, sliderValue);
        PlayerPrefs.Save(); // تأكيد الحفظ
    }
    public void SetMusicVolume(float sliderValue)
    {
        SetMixerVolume(MusicVolKey, sliderValue);
        PlayerPrefs.SetFloat(MusicVolKey, sliderValue);
        PlayerPrefs.Save();
    }
    public void SetSFXVolume(float sliderValue)
    {
        SetMixerVolume(SFXVolKey, sliderValue);
        PlayerPrefs.SetFloat(SFXVolKey, sliderValue);
        PlayerPrefs.Save();
    }
}