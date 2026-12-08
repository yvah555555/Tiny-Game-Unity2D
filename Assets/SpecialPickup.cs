using UnityEngine;

public class SpecialPickup : MonoBehaviour
{
    public enum PickupType { Heal, Magnet, Bomb, Chest }

    public PickupType pickupType = PickupType.Heal;
    public float healAmount = 40f;
    public float bombRadius = 15f;
    public float bombDamage = 9999f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        switch (pickupType)
        {
            case PickupType.Heal:
                if (PlayerController.Instance != null)
                {
                    PlayerController.Instance.Heal(healAmount);
                }
                break;

            case PickupType.Magnet:
                ExperienceGem[] allGems = FindObjectsByType<ExperienceGem>();
                for (int i = 0; i < allGems.Length; i++)
                {
                    allGems[i].isMagnetized = true;
                }
                break;

            case PickupType.Bomb:
                EnemyController[] allEnemies = FindObjectsByType<EnemyController>();
                for (int i = 0; i < allEnemies.Length; i++)
                {
                    if (Vector2.Distance(transform.position, allEnemies[i].transform.position) <= bombRadius)
                    {
                        allEnemies[i].TakeDamage(bombDamage, true);
                    }
                }
                break;

            case PickupType.Chest:
                if (UpgradeManager.Instance != null)
                {
                    UpgradeManager.Instance.ShowUpgradeOptions();
                }
                break;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayExp();
        }

        Destroy(gameObject);
    }
}