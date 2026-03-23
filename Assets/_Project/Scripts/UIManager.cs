using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public PlayerStats playerStats;       // 拖入玩家
    public GunController gunController;   // 拖入玩家

    [Header("UI 元素")]
    public Slider healthSlider;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI gunNameText;
    public TextMeshProUGUI healthText;    // 新增：血量文字显示 

   //新增
    [Header("其他设置")]
    public bool showHealthNumbers = true; // 是否显示血量数字
    public bool animateHealthChange = true; // 是否平滑过渡
    public float healthUpdateSpeed = 8f;   // 血量更新速度

    private float displayHealth;          // 用于平滑显示的当前血量
    private float displayMaxHealth;       // 用于平滑显示的最大血量

    void Start()
    {
        //// 初始化血条最大值
        //healthSlider.maxValue = playerStats.baseMaxHealth;
        // 新增：初始化血量显示
        if (playerStats != null)
        {
            // 设置血条最大值
            healthSlider.maxValue = playerStats.maxHealth;
            healthSlider.value = playerStats.currentHealth;

            // 初始化显示值
            displayHealth = playerStats.currentHealth;
            displayMaxHealth = playerStats.maxHealth;

            // 更新血量文字
            UpdateHealthText();
        }

    }

    void Update()
    {
        //// 更新血量
        //healthSlider.value = playerStats.currentHealth;

        //新增：在Update中更新displayHealth和displayMaxHealth=====
        if (playerStats != null)
        {
            // 更新血条最大值（如果最大血量变化了）
            if (healthSlider.maxValue != playerStats.maxHealth)
            {
                healthSlider.maxValue = playerStats.maxHealth;
                displayMaxHealth = playerStats.maxHealth; // 同时更新显示的最大血量
            }

            // 平滑过渡当前血量
            if (animateHealthChange)
            {
                // 使用Lerp实现平滑过渡
                displayHealth = Mathf.Lerp(displayHealth, playerStats.currentHealth, Time.deltaTime * healthUpdateSpeed);
                displayMaxHealth = Mathf.Lerp(displayMaxHealth, playerStats.maxHealth, Time.deltaTime * healthUpdateSpeed);
            }
            else
            {
                // 直接更新
                displayHealth = playerStats.currentHealth;
                displayMaxHealth = playerStats.maxHealth;
            }

            // 更新血条显示
            healthSlider.value = displayHealth;

            // 更新血量文字
            UpdateHealthText();
        }
        //=======

        // 更新弹药和枪名
        if (gunController.currentGun != null)
        {
            gunNameText.text = gunController.currentGun.gunName;

            if (gunController.currentGun.isSpecialPistol)
                ammoText.text = "USE HP"; // 特殊手枪显示消耗生命
            else
                ammoText.text = gunController.GetCurrentAmmo().ToString();
        }
    }

    //新增血量更新
    void UpdateHealthText()
    {
        if (!showHealthNumbers || healthText == null) return;

        // 计算显示的血量数值(显示小数点
        healthText.text = $"{displayHealth:F1} / {displayMaxHealth:F1}";
        //int current = Mathf.RoundToInt(displayHealth);
        //int max = Mathf.RoundToInt(displayMaxHealth);

        //// 设置文字内容
        //healthText.text = $"{current} / {max}";

    }

}