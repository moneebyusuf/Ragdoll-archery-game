using UnityEngine;

public class GlobalArrowManager : MonoBehaviour
{
    public static GlobalArrowManager Instance;

    [Header("All Available Player Arrows")]
    [Tooltip("ضع هنا السهم الأساسي في العنصر 0، والأسهم القابلة للشراء في العناصر 1، 2، 3")]
    public GameObject[] allArrowPrefabs;

    // الفهرس الحالي للسهم المختار
    public int currentSelectedIndex = 0;

    // ================================================================
    // الإضافة الجديدة: إدارة العملة (Money)
    // ================================================================
    private int _playerMoney = 0;
    private const string MONEY_KEY = "PlayerTotalMoney";
    // ================================================================

    // مفاتيح حفظ البيانات للأسهم
    public const string ARROW_2_UNLOCKED_KEY = "Arrow2Unlocked";
    public const string ARROW_3_UNLOCKED_KEY = "Arrow3Unlocked";
    public const string ARROW_4_UNLOCKED_KEY = "Arrow4Unlocked";
    private const string SELECTED_ARROW_KEY = "SelectedArrowIndex";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // تحميل البيانات عند البدء
            LoadSelection();
            LoadMoney();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ================================================================
    // دوال العملة الجديدة
    // ================================================================
    public int GetMoney()
    {
        return _playerMoney;
    }

    // دالة لزيادة المال (تستدعى عند قتل عدو)
    public void AddMoney(int amount)
    {
        _playerMoney += amount;
        SaveMoney();
    }

    // دالة لخصم المال (تستدعى عند الشراء)
    // تعيد true إذا تمت العملية بنجاح، و false إذا لم يكن الرصيد كافياً
    public bool SpendMoney(int amount)
    {
        if (_playerMoney >= amount)
        {
            _playerMoney -= amount;
            SaveMoney();
            return true;
        }
        return false;
    }

    private void LoadMoney()
    {
        _playerMoney = PlayerPrefs.GetInt(MONEY_KEY, 0);
    }

    private void SaveMoney()
    {
        PlayerPrefs.SetInt(MONEY_KEY, _playerMoney);
        PlayerPrefs.Save();
    }
    // ================================================================


    // ... (باقي دوال الأسهم: IsArrowUnlocked, UnlockArrow, SelectArrow, GetCurrentSelectedPrefab تبقى كما هي تماماً) ...
    public bool IsArrowUnlocked(int index)
    {
        if (index == 0) return true;
        if (index == 1) return PlayerPrefs.GetInt(ARROW_2_UNLOCKED_KEY, 0) == 1;
        if (index == 2) return PlayerPrefs.GetInt(ARROW_3_UNLOCKED_KEY, 0) == 1;
        if (index == 3) return PlayerPrefs.GetInt(ARROW_4_UNLOCKED_KEY, 0) == 1;
        return false;
    }

    public void UnlockArrow(int index)
    {
        if (index == 1) PlayerPrefs.SetInt(ARROW_2_UNLOCKED_KEY, 1);
        else if (index == 2) PlayerPrefs.SetInt(ARROW_3_UNLOCKED_KEY, 1);
        else if (index == 3) PlayerPrefs.SetInt(ARROW_4_UNLOCKED_KEY, 1);
        PlayerPrefs.Save();
    }

    public void SelectArrow(int index)
    {
        if (IsArrowUnlocked(index))
        {
            currentSelectedIndex = index;
            PlayerPrefs.SetInt(SELECTED_ARROW_KEY, index);
            PlayerPrefs.Save();
            Debug.Log("Arrow " + index + " selected.");
        }
    }

    private void LoadSelection()
    {
        currentSelectedIndex = PlayerPrefs.GetInt(SELECTED_ARROW_KEY, 0);
    }

    public GameObject GetCurrentSelectedPrefab()
    {
        if (allArrowPrefabs != null && currentSelectedIndex < allArrowPrefabs.Length)
        {
            return allArrowPrefabs[currentSelectedIndex];
        }
        return null;
    }
    public void ReloadDataAfterReset()
    {
        // إعادة تحميل القيم من PlayerPrefs (التي أصبحت الآن فارغة أو أصفار)
        LoadSelection();
        LoadMoney();

        // ضمان أن السهم المختار يعود للسهم الافتراضي الأول
        currentSelectedIndex = 0;

        Debug.Log("GlobalArrowManager: تم تصفير الذاكرة الداخلية بنجاح.");
    }
}