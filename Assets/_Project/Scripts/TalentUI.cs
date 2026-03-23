using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class TalentUI : MonoBehaviour
{
    public GameObject talentPanel;
    public List<TalentData> allAvailableTalents; // 所有可能出现的天赋池
    public GameObject cards; // 引用三个卡片UI组件
    public Transform cardsParent;

    public void ShowSelection()
    {
        Time.timeScale = 0; // 暂停游戏
        talentPanel.SetActive(true);
        foreach (Transform child in cardsParent)
        {
            Destroy(child.gameObject);
        }

        // 随机抽取3个不重复的天赋
        List<TalentData> selection = GetRandomTalents(3);
        foreach (TalentData data in selection)
        {
            GameObject newCard = Instantiate(cards, cardsParent);
            TalentCard cardScript = newCard.GetComponent<TalentCard>();
            if (cardScript != null)
            {
                cardScript.Setup(data, this);
            }
        }
    }

    public void SelectTalent(TalentData talent)
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<TalentManager>().AddTalent(talent);
        talentPanel.SetActive(false);
        Time.timeScale = 1; // 恢复游戏
    }

    private List<TalentData> GetRandomTalents(int count)
    {
        // 简单的洗牌算法抽取
        List<TalentData> pool = new List<TalentData>(allAvailableTalents);
        List<TalentData> result = new List<TalentData>();
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return result;
    }
}