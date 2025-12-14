using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuShopController : MonoBehaviour
{
    // ============================================================
    // <<< الإضافة الجديدة: مراجع اللوحات (Panels) >>>
    // ============================================================
    [Header("Panel References")]
    [Tooltip("اسحب هنا اللوحة التي تحتوي على القائمة الرئيسية (Play, Settings...)")]
    public GameObject mainMenuPanel;

    [Tooltip("اسحب هنا اللوحة التي تحتوي على المتجر (هذا الكائن نفسه عادة)")]
    public GameObject shopPanel;
    // ============================================================


    [Header("Arrow Prices")]
    // الأسعار ستعتمد على الـ Max Score الذي حددته أنت، لذا ضعها هنا يدوياً
    public int priceArrow2 = 10;
    public int priceArrow3 = 25;
    public int priceArrow4 = 50;

    [Header("UI References")]
    public Button buyButton2;
    public Button buyButton3;
    public Button buyButton4;

    // نص لعرض الرصيد الحالي في القائمة الرئيسية
    public TextMeshProUGUI moneyText;

    void Start()
    {
        // عند بدء اللعبة في القائمة الرئيسية، نتأكد أن المتجر مغلق والقائمة مفتوحة
        // (اختياري، يعتمد على كيف رتبت المشهد في المحرر)
        /*
        if (shopPanel != null) shopPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        */

        // تحديث الواجهة (إذا كان المتجر مفتوحاً)
        UpdateUI();
    }

    // ============================================================
    // <<< الإضافة الجديدة: دالة زر الرجوع >>>
    // ============================================================
    // اربط هذه الدالة بزر الخروج في المتجر
    public void OnBackButtonClicked()
    {
        // إخفاء لوحة المتجر
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        // إظهار لوحة القائمة الرئيسية
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }

        Debug.Log("Back to Main Menu.");
    }
    // ============================================================


    // ... (باقي دوال الشراء OnBuyArrow2Clicked وغيرها تبقى كما هي) ...
    public void OnBuyArrow2Clicked()
    {
        if (GlobalArrowManager.Instance.IsArrowUnlocked(1))
        {
            GlobalArrowManager.Instance.SelectArrow(1);
            UpdateUI();
            return;
        }
        if (GlobalArrowManager.Instance.SpendMoney(priceArrow2))
        {
            GlobalArrowManager.Instance.UnlockArrow(1);
            GlobalArrowManager.Instance.SelectArrow(1);
            Debug.Log("تم شراء السهم 2 بنجاح!");
        }
        UpdateUI();
    }

    public void OnBuyArrow3Clicked()
    {
        if (GlobalArrowManager.Instance.IsArrowUnlocked(2))
        {
            GlobalArrowManager.Instance.SelectArrow(2);
            UpdateUI();
            return;
        }
        if (GlobalArrowManager.Instance.SpendMoney(priceArrow3))
        {
            GlobalArrowManager.Instance.UnlockArrow(2);
            GlobalArrowManager.Instance.SelectArrow(2);
            Debug.Log("تم شراء السهم 3 بنجاح!");
        }
        UpdateUI();
    }

    public void OnBuyArrow4Clicked()
    {
        if (GlobalArrowManager.Instance.IsArrowUnlocked(3))
        {
            GlobalArrowManager.Instance.SelectArrow(3);
            UpdateUI();
            return;
        }
        if (GlobalArrowManager.Instance.SpendMoney(priceArrow4))
        {
            GlobalArrowManager.Instance.UnlockArrow(3);
            GlobalArrowManager.Instance.SelectArrow(3);
            Debug.Log("تم شراء السهم 4 بنجاح!");
        }
        UpdateUI();
    }


    private void UpdateUI()
    {
        if (GlobalArrowManager.Instance == null) return;

        int currentMoney = GlobalArrowManager.Instance.GetMoney();

        if (moneyText != null)
        {
            moneyText.text = "Money: " + currentMoney.ToString();
        }

        if (buyButton2) buyButton2.interactable = GlobalArrowManager.Instance.IsArrowUnlocked(1) || currentMoney >= priceArrow2;
        if (buyButton3) buyButton3.interactable = GlobalArrowManager.Instance.IsArrowUnlocked(2) || currentMoney >= priceArrow3;
        if (buyButton4) buyButton4.interactable = GlobalArrowManager.Instance.IsArrowUnlocked(3) || currentMoney >= priceArrow4;
    }

    [ContextMenu("Reset All Purchases & Money")]
    public void ResetPurchases()
    {
        PlayerPrefs.DeleteKey(GlobalArrowManager.ARROW_2_UNLOCKED_KEY);
        PlayerPrefs.DeleteKey(GlobalArrowManager.ARROW_3_UNLOCKED_KEY);
        PlayerPrefs.DeleteKey(GlobalArrowManager.ARROW_4_UNLOCKED_KEY);
        PlayerPrefs.DeleteKey("SelectedArrowIndex");
        PlayerPrefs.DeleteKey("PlayerTotalMoney");
        PlayerPrefs.Save();
        UpdateUI();
        Debug.Log("تم مسح كل شيء (المشتريات والمال).");
    }
    public void OpenShop()
    {
        // إخفاء حاوية القائمة الرئيسية
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        // إظهار لوحة المتجر
        if (shopPanel != null) shopPanel.SetActive(true);

        // تحديث الواجهة لعرض الرصيد الحالي
        UpdateUI();
    }
    public void OnResetProgressButtonClicked()
    {
        // تحذير: هذا السطر يمسح كل شيء تم حفظه بواسطة PlayerPrefs في مشروعك
        // بما في ذلك أعلى نتيجة، النقود، وحالة شراء الأسهم.
        PlayerPrefs.DeleteAll();
        Debug.LogWarning("!!! تم حذف جميع بيانات التقدم !!!");

        // خطوة مهمة جداً: تحديث المدير العالمي بالوضع الجديد
        if (GlobalArrowManager.Instance != null)
        {
            GlobalArrowManager.Instance.ReloadDataAfterReset();
        }

        // تحديث واجهة المتجر فوراً لتظهر الأسهم مغلقة والرصيد صفر
        UpdateUI();
    }
}