using UnityEngine;

[CreateAssetMenu(fileName = "New Gun", menuName = "Roguelike/Gun Data")]
public class GunData : ScriptableObject
{
    public string gunName;
    public GameObject bulletPrefab;
    public GameObject thrownPrefab; // 投掷出去后的物理模型
    public int maxAmmo;
    public float fireRate;
    public float recoilForce;
    public float damage;
    public bool isSpecialPistol = false;
    [Header("霰弹枪专用")]
    public int pelletCount = 1;      // 一次射击出的子弹数（普通枪填 1）
    public float spreadAngle = 0f;   // 散布的角度（普通枪填 0）
}