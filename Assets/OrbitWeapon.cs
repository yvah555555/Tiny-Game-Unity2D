using System.Collections.Generic;
using UnityEngine;

public class OrbitWeapon : MonoBehaviour
{
    [Header("Cấu hình Vũ khí Xoay")]
    public GameObject orbitPrefab;
    public int count = 0;
    public float damage = 20f;
    public float orbitRadius = 2.2f;
    public float orbitSpeed = 180f;

    private float currentAngle = 0f;
    private List<GameObject> spawnedOrbits = new List<GameObject>();

    private void Start()
    {
        RebuildOrbits();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || spawnedOrbits.Count == 0) return;

        currentAngle += orbitSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        float angleStep = 360f / spawnedOrbits.Count;

        for (int i = 0; i < spawnedOrbits.Count; i++)
        {
            if (spawnedOrbits[i] == null) continue;

            float angle = (currentAngle + angleStep * i) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * orbitRadius;
            spawnedOrbits[i].transform.position = transform.position + offset;
        }
    }

    public void AddOrb(int amount = 1)
    {
        count += amount;
        RebuildOrbits();
    }

    public void RebuildOrbits()
    {
        for (int i = 0; i < spawnedOrbits.Count; i++)
        {
            if (spawnedOrbits[i] != null)
            {
                Destroy(spawnedOrbits[i]);
            }
        }
        spawnedOrbits.Clear();

        if (orbitPrefab == null || count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(orbitPrefab, transform.position, Quaternion.identity);
            OrbitProjectile proj = obj.GetComponent<OrbitProjectile>();
            if (proj != null)
            {
                proj.damage = damage;
            }
            spawnedOrbits.Add(obj);
        }
    }

    public void UpdateDamage(float multiplier)
    {
        damage *= multiplier;
        for (int i = 0; i < spawnedOrbits.Count; i++)
        {
            if (spawnedOrbits[i] != null)
            {
                OrbitProjectile proj = spawnedOrbits[i].GetComponent<OrbitProjectile>();
                if (proj != null) proj.damage = damage;
            }
        }
    }
}