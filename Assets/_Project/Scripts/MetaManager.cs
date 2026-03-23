using UnityEngine;

public static class MetaManager
{
    // 基础数据
    public static int TotalCurrency { get { return PlayerPrefs.GetInt("Currency", 0); } set { PlayerPrefs.SetInt("Currency", value); } }
    public static int MaxDepthReached { get { return PlayerPrefs.GetInt("MaxDepth", 0); } set { PlayerPrefs.SetInt("MaxDepth", value); } }
    // 升级项等级
    public static int HealthLevel { get { return PlayerPrefs.GetInt("HealthLevel", 0); } set { PlayerPrefs.SetInt("HealthLevel", value); } }
    public static int AmmoLevel { get { return PlayerPrefs.GetInt("AmmoLevel", 0); } set { PlayerPrefs.SetInt("AmmoLevel", value); } }
    // 获取实际数值
    public static float GetBonusHealth() => HealthLevel * 2f; // 每级加2血
    public static int GetBonusAmmo() => AmmoLevel * 5;      // 每级加5发子弹
    public static void Save() => PlayerPrefs.Save();
}