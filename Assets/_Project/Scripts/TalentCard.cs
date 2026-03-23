using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TalentCard : MonoBehaviour
{
    [Header("UI 引用")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    private TalentData talentData;
    private TalentUI manager;

    // 由 TalentUI 脚本在生成时调用
    public void Setup(TalentData data, TalentUI uiManager)
    {
        talentData = data;
        manager = uiManager;

        // 将数据应用到 UI 元素
        nameText.text = data.talentName;
        descriptionText.text = data.description;
        iconImage.sprite = data.icon;

        // 绑定按钮点击事件
        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(OnCardClicked);
    }

    private void OnCardClicked()
    {
        // 告诉管理器玩家选了哪一个
        manager.SelectTalent(talentData);
    }
}