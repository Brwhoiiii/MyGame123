using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public TextMeshProUGUI currencyText;
    public TextMeshProUGUI healthInfoText;
    public TextMeshProUGUI ammoInfoText;
    public TextMeshProUGUI healthUpcost;
    public TextMeshProUGUI ammoUpcost;

    public int baseUpgradeCost = 100;

    void Start()
    {
        UpdateUI();
        int healthcost = (MetaManager.HealthLevel + 1) * baseUpgradeCost;
        healthUpcost.text = $"升级费用: {healthcost}";
        int ammocost = (MetaManager.AmmoLevel + 1) * baseUpgradeCost;
        ammoUpcost.text = $"升级费用: {ammocost}";
    }

    void UpdateUI()
    {
        currencyText.text = $"现有资源: {MetaManager.TotalCurrency}";
        healthInfoText.text = $"生命等级: {MetaManager.HealthLevel}\n(当前加成: +{MetaManager.GetBonusHealth()}HP)";
        ammoInfoText.text = $"弹药等级: {MetaManager.AmmoLevel}\n(当前加成: +{MetaManager.GetBonusAmmo()}发)";
    }

    public void UpgradeHealth()
    {
        int cost = (MetaManager.HealthLevel + 1) * baseUpgradeCost;
        healthUpcost.text = $"升级费用: {cost}";
        if (MetaManager.TotalCurrency >= cost)
        {
            MetaManager.TotalCurrency -= cost;
            MetaManager.HealthLevel++;
            MetaManager.Save();
            UpdateUI();
        }
    }

    public void UpgradeAmmo()
    {
        int cost = (MetaManager.AmmoLevel + 1) * baseUpgradeCost;
        ammoUpcost.text = $"升级费用: {cost}";
        if (MetaManager.TotalCurrency >= cost)
        {
            MetaManager.TotalCurrency -= cost;
            MetaManager.AmmoLevel++;
            MetaManager.Save();
            UpdateUI();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game"); 
    }
}