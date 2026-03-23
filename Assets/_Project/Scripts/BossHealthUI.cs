using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthUI : MonoBehaviour
{
    public static BossHealthUI Instance; // 单例，方便 Boss 脚本直接调用

    [Header("UI 引用")]
    public GameObject rootPanel; // BossHealthBar 的根物体
    public Slider healthSlider;
    public TextMeshProUGUI bossNameText;

    [Header("动画设置")]
    public float lerpSpeed = 5f; // 血条跟随的平滑速度
    private float targetFillAmount;

    private EnemyStats currentBossStats;

    void Awake()
    {
        Instance = this;
        rootPanel.SetActive(false); // 初始隐藏
    }

    // 由 Boss 脚本在生成时调用
    public void ShowBossBar(EnemyStats stats, string bossName)
    {
        currentBossStats = stats;
        bossNameText.text = bossName;

        healthSlider.maxValue = stats.maxHealth;
        healthSlider.value = stats.maxHealth;
        targetFillAmount = stats.maxHealth;

        rootPanel.SetActive(true);
    }

    void Update()
    {
        if (currentBossStats == null)
        {
            if (rootPanel.activeSelf) rootPanel.SetActive(false);
            return;
        }

        // 平滑更新血条，让掉血看起来更自然
        targetFillAmount = currentBossStats.currentHealth;
        healthSlider.value = Mathf.Lerp(healthSlider.value, targetFillAmount, Time.deltaTime * lerpSpeed);

        // 如果 Boss 死了，隐藏血条
        if (currentBossStats.currentHealth <= 0)
        {
            rootPanel.SetActive(false);
            currentBossStats = null;
        }
    }
}