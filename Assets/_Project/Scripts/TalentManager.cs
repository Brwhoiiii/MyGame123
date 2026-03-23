using System.Collections.Generic;
using UnityEngine;
using static TalentData;

public class TalentManager : MonoBehaviour
{
    [Header("天赋状态")]
    public bool hasDash = false;
    public bool hasHitToReload = false;
    public float hitReloadChance = 0f;
    public float recoilMultiplier = 1f;
    public int extraMaxAmmo = 0;
    public bool hasInvincibleSwitch = false;
    public bool hasKillHeal = false;
    public bool hasImpactSpeed = false;
    private PlayerStats stats;
    private GunController gunController;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        gunController = GetComponent<GunController>();
    }

    public void AddTalent(TalentData talent)
    {
        switch (talent.type)
        {
            case TalentType.Dash:
                hasDash = true;
                break;
            case TalentType.HitToReload:
                hasHitToReload = true;
                hitReloadChance = talent.value;
                break;
            case TalentType.RecoilBoost:
                recoilMultiplier *= talent.value;
                break;
            case TalentType.MaxAmmo:
                extraMaxAmmo += (int)talent.value;
                // 立即给当前武器加点子弹
                gunController.RestoreAmmo(extraMaxAmmo);
                break;
            case TalentType.KillHeal:
               hasKillHeal= true;
                break;
            case TalentType.ImpactSpeed:
               hasImpactSpeed = true;
                break;

        }
    }
}