using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // ============================================================
    // مصفوفات الأعداء لكل مستوى
    // ============================================================
    [Header("Enemy Pools (Per Level)")]
    [Tooltip("اسحب هنا الأعداء المخصصين للمستوى 1 (السكور 0-10)")]
    public GameObject[] enemyPrefabsLvl1;
    [Tooltip("اسحب هنا الأعداء المخصصين للمستوى 2 (السكور 11-30)")]
    public GameObject[] enemyPrefabsLvl2;
    [Tooltip("اسحب هنا الأعداء المخصصين للمستوى 3 (السكور 31-81)")]
    public GameObject[] enemyPrefabsLvl3;
    [Tooltip("اسحب هنا الأعداء المخصصين للمستوى 4 (السكور 82+)")]
    public GameObject[] enemyPrefabsLvl4;

    [Header("Spawn Area (World)")]
    public Transform spawnBottomLeft;
    public Transform spawnTopRight;

    [Header("Game Info")]
    [Tooltip("العدد الإجمالي للأعداء في هذا المستوى (شرط الفوز)")]
    public int maxEnemies = 150;
    public bool isGameOver = false;

    [Header("Level thresholds")]
    public int level1Limit = 10;
    public int level2Limit = 30;
    public int level3Limit = 81;

    [Header("Menu & End Screen Settings")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    public string menuSceneName = "MainMenu";
    public float delayBeforeMenu = 3f;

    [Header("UI References (TMPro)")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI maxScoreText;
    private int _activeEnemiesCount = 0;
    private int _currentScore = 0;
    private int _enemiesSpawnedSoFar = 0;

    // >>> التعديل الجديد 1: متغير لتتبع عدد الأعداء الأحياء حالياً <<<
    // >>> ==================================================== <<<

    private int _maxScore = 0;
    private const string MaxScoreKey = "HighScoreSaveData";

    private Transform[] cachedPlayerTargets;
    private bool _isSpawningWave = false;
    private Coroutine _refillCoroutine = null;
    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        _maxScore = PlayerPrefs.GetInt(MaxScoreKey, 0);
        _currentScore = 0;
        _enemiesSpawnedSoFar = 0; // تصفير العداد
        _isSpawningWave = false;
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        StartCoroutine(FindPlayerTargetsWithRetry());
        UpdateScoreUI();

        // البدء بأول موجة
        EnsureEnemiesForCurrentLevel();
    }

    // ... (FindPlayerTargetsWithRetry, GetRandomSpawnPos, FindPlayerTargets تبقى كما هي) ...
    private System.Collections.IEnumerator FindPlayerTargetsWithRetry() { while (cachedPlayerTargets == null || cachedPlayerTargets.Length == 0) { FindPlayerTargets(); if (cachedPlayerTargets != null && cachedPlayerTargets.Length > 0) yield break; yield return new WaitForSeconds(0.25f); } }
    private Vector3 GetRandomSpawnPos() { if (spawnBottomLeft != null && spawnTopRight != null) { float x = Random.Range(spawnBottomLeft.position.x, spawnTopRight.position.x); float y = Random.Range(spawnBottomLeft.position.y, spawnTopRight.position.y); return new Vector3(x, y, 0f); } Debug.LogWarning("Spawn corners not assigned! Using (0,0)."); return Vector3.zero; }
    void FindPlayerTargets() { /* ... (نفس كود الدالة السابقة) ... */ GameObject playerRoot = GameObject.FindGameObjectWithTag("Player"); if (playerRoot == null) { Debug.LogWarning("GameManager: لم يتم العثور على أي كائن يحمل التاغ 'Player' في السين!"); return; } Debug.Log("GameManager: وجدنا اللاعب: " + playerRoot.name); Transform head = null; Transform chest = null; Transform[] allChildren = playerRoot.GetComponentsInChildren<Transform>(true); foreach (var t in allChildren) { if (t.name == "Head2") head = t; else if (t.name == "Chest") chest = t; } if (head == null || chest == null) { Debug.LogWarning($"GameManager: لم نجد Head2 أو Chest تحت اللاعب '{playerRoot.name}'. عدد الترانسفورمز التي فحصناها: {allChildren.Length}"); } var list = new System.Collections.Generic.List<Transform>(); if (head != null) list.Add(head); if (chest != null) list.Add(chest); cachedPlayerTargets = list.ToArray(); if (cachedPlayerTargets.Length > 0) { Debug.Log("GameManager: Player targets ready: " + cachedPlayerTargets.Length); } }
    // دالة تتأكد إن عدد الأعداء الأحياء يطابق المستوى الحالي
    private void EnsureEnemiesForCurrentLevel()
    {
        if (isGameOver) return;

        int desiredCount = GetEnemiesPerWaveBasedOnLevel(); // 1 أو 2 أو 3 أو 4 حسب السكور

        // طالما عدد الأعداء أقل من المطلوب، سباوِن أعداء جداد
        while (_activeEnemiesCount < desiredCount && _enemiesSpawnedSoFar < maxEnemies)
        {
            SpawnSingleEnemy();
        }
    }
    private IEnumerator DelayedEnsureEnemies()
    {
        // انتظر ثانيتين قبل تعويض العدو
        yield return new WaitForSeconds(2f);

        EnsureEnemiesForCurrentLevel();

        // بعد ما يخلص، فرّغ المرجع عالكوروتين
        _refillCoroutine = null;
    }


    // ============================================================
    // تعديل دالة EnemyKilled لتطبيق المنطق الجديد
    // ============================================================
    public void EnemyKilled()
    {
        if (isGameOver) return;

        _currentScore++;

        // نقص عدد الأعداء الأحياء
        _activeEnemiesCount = Mathf.Max(0, _activeEnemiesCount - 1);

        // تحديث الهاي سكور والفلوس
        if (_currentScore > _maxScore)
        {
            _maxScore = _currentScore;
            PlayerPrefs.SetInt(MaxScoreKey, _maxScore);
            PlayerPrefs.Save();
        }

        if (GlobalArrowManager.Instance != null)
        {
            GlobalArrowManager.Instance.AddMoney(1);
        }

        UpdateScoreUI();

        // لو خلصنا كل المخزون → فوز
        if (_currentScore >= maxEnemies)
        {
            WinGame();
            return;
        }

        // هنا المهم: تأكد دائماً إن عدد الأعداء في السين
        // يطابق المستوى الحالي (1/2/3/4…)
        if (!isGameOver && _refillCoroutine == null)
        {
            _refillCoroutine = StartCoroutine(DelayedEnsureEnemies());
        }
    }



    // ... (GetEnemiesPerWaveBasedOnLevel, GetCurrentLevelEnemyPool, StartNextWave, SpawnWaveCoroutine تبقى كما هي) ...
    private int GetEnemiesPerWaveBasedOnLevel() { if (_currentScore <= level1Limit) return 1; if (_currentScore <= level2Limit) return 2; if (_currentScore <= level3Limit) return 3; return 4; }
    private GameObject[] GetCurrentLevelEnemyPool() { if (_currentScore <= level1Limit) return enemyPrefabsLvl1; if (_currentScore <= level2Limit) return enemyPrefabsLvl2; if (_currentScore <= level3Limit) return enemyPrefabsLvl3; return enemyPrefabsLvl4; }
    private void StartNextWave() { if (_isSpawningWave || isGameOver) return; StartCoroutine(SpawnWaveCoroutine()); }
    private IEnumerator SpawnWaveCoroutine() { _isSpawningWave = true; yield return new WaitForSeconds(2f); int countToSpawn = GetEnemiesPerWaveBasedOnLevel(); for (int i = 0; i < countToSpawn; i++) { if (isGameOver || _enemiesSpawnedSoFar >= maxEnemies) break; SpawnSingleEnemy(); yield return new WaitForSeconds(0.3f); } _isSpawningWave = false; }

    // ============================================================
    // تعديل دالة SpawnSingleEnemy
    // ============================================================
    private void SpawnSingleEnemy()
    {
        GameObject[] currentPool = GetCurrentLevelEnemyPool();
        if (currentPool == null || currentPool.Length == 0)
        {
            Debug.LogWarning("No enemy prefabs for this level!");
            return;
        }

        int randomIndex = Random.Range(0, currentPool.Length);
        GameObject enemyToSpawn = currentPool[randomIndex];

        Vector3 spawnPos = GetRandomSpawnPos();
        GameObject newEnemy = Instantiate(enemyToSpawn, spawnPos, Quaternion.identity);

        _enemiesSpawnedSoFar++;
        _activeEnemiesCount++;   // مهم جداً

        EnemyAIController newAI = newEnemy.GetComponentInChildren<EnemyAIController>();
        if (newAI != null)
        {
            newAI.InitializeEnemy(cachedPlayerTargets);
        }
    }

    // ============================================================


    // ... (WinGame, GameOver, ReturnToMenuCoroutine, UpdateScoreUI تبقى كما هي) ...
    public void WinGame() { if (isGameOver) return; isGameOver = true; StopAllCoroutines(); Debug.Log("YOU WIN! All enemies defeated."); if (victoryPanel != null) victoryPanel.SetActive(true); StartCoroutine(ReturnToMenuCoroutine()); }
    public void GameOver() { if (isGameOver) return; isGameOver = true; StopAllCoroutines(); Debug.Log("!!! GAME OVER !!!"); if (gameOverPanel != null) gameOverPanel.SetActive(true); StartCoroutine(ReturnToMenuCoroutine()); }
    private IEnumerator ReturnToMenuCoroutine() { yield return new WaitForSeconds(delayBeforeMenu); Time.timeScale = 1f; SceneManager.LoadScene(menuSceneName); }
    private void UpdateScoreUI() { if (scoreText != null) scoreText.text = "Score: " + _currentScore.ToString(); if (maxScoreText != null) maxScoreText.text = "Max Score: " + _maxScore.ToString(); }
}