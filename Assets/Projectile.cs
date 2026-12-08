using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public float damage = 15f;
    public float lifeTime = 3f;
    public int pierceCount = 0;
    public float critChance = 0f;
    public float critMultiplier = 2f;

    private Vector2 moveDirection;
    private int remainingHits;
    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    public void Setup(Vector2 direction, float spd, float dmg, int pierce, float crit, float critMult = 2f)
    {
        moveDirection = direction.normalized;
        speed = spd;
        damage = dmg;
        pierceCount = pierce;
        critChance = crit;
        critMultiplier = critMult;
        remainingHits = 1 + pierceCount;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifeTime);
    }

    private void Start()
    {
        if (remainingHits <= 0)
        {
            remainingHits = 1 + pierceCount;
        }
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
            return;
        }

        if (!other.CompareTag("Enemy")) return;

        GameObject target = other.gameObject;
        if (hitEnemies.Contains(target)) return;

        EnemyController enemy = target.GetComponent<EnemyController>();
        if (enemy != null)
        {
            hitEnemies.Add(target);

            bool isCrit = Random.value < critChance;
            float finalDamage = isCrit ? damage * critMultiplier : damage;
            enemy.TakeDamage(finalDamage, isCrit);

            remainingHits--;
            if (remainingHits <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}