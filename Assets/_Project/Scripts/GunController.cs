using System;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [System.Serializable]
    public struct GunModelMapping
    {
        public string gunName;
        public GameObject modelObject;
    }

    [Header("视觉与挂载")]
    public List<GunModelMapping> gunModels;
    public Transform firePoint;
    public Transform gunPivot;
    [Header("当前装备")]
    public GunData currentGun;
    public GunData specialPistol; 

    private int currentAmmo;
    private float nextFireTime;
    private RecoilMovement movement; 
    private PlayerStats stats;      
    private Camera mainCam;


    void Start()
    {
        movement = GetComponent<RecoilMovement>();
        stats = GetComponent<PlayerStats>();
        EquipGun(currentGun);
        //原代码：
        //mainCam = Camera.main;

        // 新加代码：改为获取 Pixel Camera
        GameObject pixelCamObj = GameObject.Find("pixel Camera");
        if (pixelCamObj != null)
        {
            mainCam = pixelCamObj.GetComponent<Camera>();
        }
        else
        {
            mainCam = Camera.main;  // 如果找不到，使用主相机
        }

        Debug.Log("使用的相机是: " + mainCam.name);
        //=====

    }

    void Update()
    {
        HandleAiming();
        // 1. 射击逻辑
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            TryShoot();
        }

        // 2. 投掷逻辑 (除了特殊手枪外都可以投掷)
        if (Input.GetKeyDown(KeyCode.Q) && !currentGun.isSpecialPistol)
        {
            ThrowCurrentGun();
        }
        if(Input.GetKeyDown(KeyCode.P))
        {
            FindObjectOfType<TalentUI>().ShowSelection();
        }
    }

    void TryShoot()
    {
        if (!currentGun.isSpecialPistol && currentAmmo <= 0)
        {
            EquipGun(specialPistol);
            return;
        }

        if (currentGun.isSpecialPistol)
        {
            stats.TakeDamage(1);
        }
        else
        {
            currentAmmo--;
        }
        CameraFollow.Instance.Shake(5.0f, 10.0f);
        float finalRecoil = currentGun.recoilForce * stats.recoilPower;
        movement.ApplyRecoil(firePoint.right, finalRecoil);
        for (int i = 0; i < currentGun.pelletCount; i++)
        {
            float randomSpread = UnityEngine.Random.Range(-currentGun.spreadAngle / 2f, currentGun.spreadAngle / 2f);
            Quaternion bulletRotation = firePoint.rotation * Quaternion.Euler(0, 0, randomSpread);

            GameObject bullet = Instantiate(currentGun.bulletPrefab, firePoint.position, bulletRotation);
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null) bulletScript.owner = this;
        }

        nextFireTime = Time.time + (currentGun.fireRate / stats.fireRateMult);
    }


    public void EquipGun(GunData newGun)
    {
        currentGun = newGun;
        currentAmmo = newGun.maxAmmo + MetaManager.GetBonusAmmo();
        // 这里可以更换枪械的模型
        foreach (var mapping in gunModels)
        {
            // 如果模型名字匹配当前枪名，显示它，否则隐藏
            mapping.modelObject.SetActive(mapping.gunName == newGun.gunName);
        }

        Debug.Log($"装备武器: {newGun.gunName} | 弹药: {currentAmmo}");
    }

    void ThrowCurrentGun()
    {
        // 实例化一个带物理特性的“投掷物”模型
        GameObject thrown = Instantiate(currentGun.thrownPrefab, transform.position, transform.rotation);
        Rigidbody rb = thrown.GetComponent<Rigidbody>();

        // 向鼠标方向扔出
        //原代码：
        //Vector3 throwDir = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position).normalized;
        //====

        // 新加：向鼠标方向扔出(修正后
        Vector3 mousePos = Input.mousePosition;
        mousePos.x /= 3f;  // 同样需要除以像素化比例
        mousePos.y /= 3f;
        mousePos.z = Mathf.Abs(mainCam.transform.position.z);

        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mousePos);
        Vector3 throwDir = (mouseWorldPos - transform.position).normalized;
        //======

        rb.AddForce(throwDir * 15f, ForceMode.Impulse);
        thrown.SetActive(true);
        // 扔掉后切回特殊手枪
        EquipGun(specialPistol);
    }
    void HandleAiming()
    {
        // 1. 获取鼠标在屏幕上的位置并转换为世界坐标
        // 我们假设游戏在 Z=0 的平面上进行
        Vector3 mouseScreenPos = Input.mousePosition;

        // 新加代码：根据像素化比例缩放鼠标坐标
        // 如果您的像素化是降低3倍分辨率，就除以3
        float pixelScale = 3f;  // 根据您的实际设置调整这个数字
        mouseScreenPos.x /= pixelScale;
        mouseScreenPos.y /= pixelScale;
        //====

        mouseScreenPos.z = Mathf.Abs(mainCam.transform.position.z); // 计算相机到 Z=0 的距离
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);

        // 2. 计算从玩家到鼠标的方向（仅限 X 和 Y）
        Vector3 lookDir = (mouseWorldPos - gunPivot.position);
        lookDir.z = 0; // 强制忽略 Z 轴偏移

        // 3. 旋转枪械指向鼠标
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        gunPivot.rotation = Quaternion.Euler(0, 0, angle);
    }
    public int GetCurrentAmmo()
    {
        return currentAmmo;
    }
    // 供子弹调用
    public void OnBulletHit()
    {
        var tm = GetComponent<TalentManager>();
        if (tm != null && tm.hasHitToReload)
        {
            if (UnityEngine.Random.value < tm.hitReloadChance)
            {
                currentAmmo = Mathf.Min(currentAmmo + 1, currentGun.maxAmmo);
            }
        }
    }
    public void RestoreAmmo(int ammo)
    {
               currentAmmo = Mathf.Min(currentAmmo + ammo, currentGun.maxAmmo);
    }
}