using UnityEngine;

public class AutoWeapon : MonoBehaviour
{
    [Header("Cấu hình Đạn & Bắn")]
    public GameObject projectilePrefab;
    public float damage = 15f;
    public float fireRate = 2f;
    public float projectileSpeed = 12f;
    public int projectileCount = 1;
    public float spreadAngle = 12f;

    [Header("Xuyên thấu & Chí mạng")]
    public int pierceCount = 0;
    [Range(0f, 1f)] public float critChance = 0.1f;
    public float critMultiplier = 2f;

    private float fireTimer = 0f;

    private void Update()
    {
        if (Time.timeScale == 0f || projectilePrefab == null) return;

        fireTimer += Time.deltaTime;
        float interval = 1f / Mathf.Max(0.1f, fireRate);

        if (fireTimer >= interval)
        {
            fireTimer = 0f;
            Fire();
        }
    }

    private void Fire()
    {
        if (Camera.main == null) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;
        Vector2 baseDirection = (mouseWorld - transform.position).normalized;
        if (baseDirection == Vector2.zero) baseDirection = Vector2.right;

        float baseAngle = Mathf.Atan2(baseDirection.y, baseDirection.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - spreadAngle * (projectileCount - 1) * 0.5f;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayShoot();

        for (int i = 0; i < projectileCount; i++)
        {
            float currentAngle = startAngle + spreadAngle * i;
            float rad = currentAngle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            Projectile proj = projObj.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.Setup(dir, projectileSpeed, damage, pierceCount, critChance, critMultiplier);
            }
        }
    }
}