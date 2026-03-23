using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; // 用于重启场景

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI 引用")]
    public GameObject gameOverPanel; // 死亡界面面板
    public TextMeshProUGUI resultText; // 显示结算详情
    public TextMeshProUGUI depthDisplay; // 游戏中左上角显示的深度
    [Header("结算数据")]
    public int currentDepth = 0;
    public int killCount = 0;

    private void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        // 更新游戏中的深度显示
        if (depthDisplay != null)
            depthDisplay.text = $"当前深度: {currentDepth}m";
    }
    public void AddKill() { killCount++; }
    public void IncreaseDepth() { currentDepth += 10; }
    public void OnPlayerDeath()
    {
        Time.timeScale = 0f; // 暂停游戏
        gameOverPanel.SetActive(true);

        // 计算收益：深度 * 10 + 击杀 * 5
        int earnedCurrency = (currentDepth / 10 * 10) + (killCount * 5);
        MetaManager.TotalCurrency += earnedCurrency;

        // 更新最高深度
        if (currentDepth > MetaManager.MaxDepthReached)
            MetaManager.MaxDepthReached = currentDepth;

        MetaManager.Save();

        // 更新结算界面文字
        resultText.text = $"最终深度: {currentDepth}m\n" +
                          $"击杀敌人: {killCount}\n" +
                          $"获得资源: {earnedCurrency}\n" +
                          $"当前总资源: {MetaManager.TotalCurrency}";
    }

    // 点击重启按钮时调用
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("UpgradeScene"); 
    }
}