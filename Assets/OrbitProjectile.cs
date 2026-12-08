using System.Collections.Generic;
using UnityEngine;

public class OrbitProjectile : MonoBehaviour
{
    public float damage = 20f;
    public float hitCooldown = 0.4f;
    public float selfRotateSpeed = 360f;

    private Dictionary<GameObject, float> lastHitTimes = new Dictionary<GameObject, float>();

    private void Update()
    {
        transform.Rotate(0f, 0f, selfRotateSpeed * Time.deltaTime);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        GameObject target = other.gameObject;
        if (lastHitTimes.TryGetValue(target, out float lastTime))
        {
            if (Time.time - lastTime < hitCooldown) return;
        }

        EnemyController enemy = target.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            lastHitTimes[target] = Time.time;
        }
    }
}