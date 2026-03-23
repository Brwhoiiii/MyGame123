using UnityEngine;
using System;
using UnityEngine.Events;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    [Header("基础属性 (Base)")]
    public float baseMaxHealth = 10f;
    public float baseAttack = 5f;
    public float baseRecoilPower = 1f; // 影响移动速度的后坐力系数
    public float baseFireRateMult = 1f; // 射击速度倍率
    public float baseCritRate = 0.05f;  // 暴击率 5%

    [Header("当前实时属性 (Current)")]
    public float currentHealth;
    public float maxHealth;
    public float attack;
    public float recoilPower;
    public float fireRateMult;
    public float critRate;

    [Header("反馈事件")]
    public UnityEvent OnHealthChanged; // 用于更新UI
    public UnityEvent OnTakeDamage;    // 用于屏幕抖动/特效
    public UnityEvent OnPlayerDeath;   // 用于结算
    [Header("受击设置")]
    public float invincibilityDuration = 1.5f; // 受伤后无敌多久
    public bool isInvincible = false;
    private Renderer[] playerRenderers; // 用于实现闪烁效果

    [Header("天赋相关")]
    public int killsNeededForHeal = 5; // 每杀5个回1血
    private int currentKillCount = 0;
    //public TalentManager tm;

    void Start()
    {
        ResetStats();
    }

    // 初始化/单局开始重置
    public void ResetStats()
    {
        maxHealth = 10f + MetaManager.GetBonusHealth(); ;
        currentHealth = maxHealth;
        attack = baseAttack;
        recoilPower = baseRecoilPower;
        fireRateMult = baseFireRateMult;
        critRate = baseCritRate;
        playerRenderers = GetComponentsInChildren<Renderer>();
        OnHealthChanged?.Invoke();
    }

    // 受击逻辑
    public void TakeDamage(float amount)
    {
        if (isInvincible) return; // 如果在无敌期，直接无视伤害

        currentHealth -= amount;
        Debug.Log($"玩家受伤！剩余血量: {currentHealth}");

        // 触发相机震动（复用之前的代码）
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.2f, 0.4f);

        if (currentHealth <= 0)
        {
            Die(); // 之前写的死亡逻辑
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }
    }
    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        // 视觉反馈：闪烁效果
        float timer = 0;
        while (timer < invincibilityDuration)
        {
            SetPlayerVisibility(false);
            yield return new WaitForSeconds(0.1f);
            SetPlayerVisibility(true);
            yield return new WaitForSeconds(0.1f);
            timer += 0.2f;
        }

        isInvincible = false;
    }
    void SetPlayerVisibility(bool visible)
    {
        foreach (var r in playerRenderers) r.enabled = visible;
    }
    // 治疗逻辑
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        OnHealthChanged?.Invoke();
    }
    public void OnEnemyKilled()
    {
        var tm = GetComponent<TalentManager>();
        if (tm.hasKillHeal)
        {
            currentKillCount++;
            if (currentKillCount >= killsNeededForHeal)
            {
                Heal(1);
                currentKillCount = 0;
                Debug.Log("触发嗜血回血！");
            }
        }
    }
    // 死亡处理
    private void Die()
    {
        GetComponent<GunController>().enabled = false;
        GetComponent<RecoilMovement>().enabled = false;
        // 隐藏玩家模型（或者播放爆炸特效）
        // gameObject.SetActive(false); 
        // 通知 GameManager 游戏结束
        GameManager.Instance.OnPlayerDeath();
    }

    // 属性变更接口（供天赋和道具调用）
    public void ApplyModifier(float value, string attributeName)
    {
        switch (attributeName.ToLower())
        {
            case "maxhealth": maxHealth += value; break;
            case "attack": attack += value; break;
            case "recoil": recoilPower += value; break;
            case "firerate": fireRateMult += value; break;
            case "crit": critRate += value; break;
        }
        OnHealthChanged?.Invoke();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(0.5f);
            Vector3 pushDir = (transform.position - other.transform.position).normalized;
            GetComponent<Rigidbody>().AddForce(pushDir * 10f, ForceMode.Impulse);
        }
    }
}