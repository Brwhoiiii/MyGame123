using UnityEngine;

[CreateAssetMenu(fileName = "New Talent", menuName = "Roguelike/Talent")]
public class TalentData : ScriptableObject
{
    public string talentName;
    [TextArea] public string description;
    public Sprite icon;

    public enum TalentType
    {
        HitToReload,
        Dash,
        RecoilBoost,
        KillHeal,
        MaxAmmo,
        Invincible,
        Multishot,
        ImpactSpeed
    }
    public TalentType type;

    public float value; // 通用数值参数（如冷却时间、回弹概率等）

}