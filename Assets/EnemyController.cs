using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    [Header("Chỉ số quái vật")]
    public float maxHealth = 30f;
    public float moveSpeed = 2.2f;
    public float contactDamage = 10f;
    public int scoreValue = 10;
    public bool isBoss = false;

    [Header("Vật phẩm rơi ra")]
    public GameObject expGemPrefab;
    public GameObject chestPrefab;
    public GameObject[] specialItemPrefabs;
    [Range(0f, 1f)] public float specialDropChance = 0.08f;

    [Header("Thanh máu trên đầu")]
    public Slider healthSlider;

    private float currentHealth;
    private Transform playerTransform;
    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Color originalColor = Color.white;
    private bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;

        if (PlayerController.Instance != null)
        {
            playerController = PlayerController.Instance;
            playerTransform = playerController.transform;
        }
        else
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
                playerController = playerObj.GetComponent<PlayerController>();
            }
        }

        UpdateHealthBar();
    }

    private void FixedUpdate()
    {
        if (isDead || playerTransform == null || rb == null) return;

        Vector2 dir = ((Vector2)playerTransform.position - rb.position).normalized;
        rb.linearVelocity = dir * moveSpeed;

        if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.05f)
        {
            spriteRenderer.flipX = dir.x < 0f;
        }
    }

    public void ApplyStageScaling(int stage)
    {
        float mult = 1f + Mathf.Max(0, stage - 1) * 0.25f;
        ApplyStageScaling(mult, 1f + Mathf.Max(0, stage - 1) * 0.15f);
    }

    public void ApplyStageScaling(float hpMultiplier, float dmgMultiplier)
    {
        maxHealth *= hpMultiplier;
        currentHealth = maxHealth;
        contactDamage *= dmgMultiplier;
        UpdateHealthBar();
    }

    public void ApplyStageScaling(float hpMultiplier, float speedMultiplier, float dmgMultiplier)
    {
        maxHealth *= hpMultiplier;
        currentHealth = maxHealth;
        moveSpeed *= speedMultiplier;
        contactDamage *= dmgMultiplier;
        UpdateHealthBar();
    }

    public void TakeDamage(float damage, bool isCrit = false)
    {
        if (isDead) return;

        currentHealth -= damage;
        UpdateHealthBar();

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ShowDamage(transform.position, damage, isCrit);
        }

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(FlashWhite());
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private IEnumerator FlashWhite()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = Mathf.Max(0f, currentHealth);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController pc = collision.gameObject.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage(contactDamage);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead) return;
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage(contactDamage);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (playerController == null) playerController = PlayerController.Instance;
        if (playerController != null)
        {
            playerController.AddScore(scoreValue > 0 ? scoreValue : 10);
        }

        if (expGemPrefab != null)
        {
            Instantiate(expGemPrefab, transform.position, Quaternion.identity);
        }

        if (isBoss && chestPrefab != null)
        {
            Instantiate(chestPrefab, transform.position + new Vector3(0.4f, 0f, 0f), Quaternion.identity);
        }
        else if (specialItemPrefabs != null && specialItemPrefabs.Length > 0 && Random.value < specialDropChance)
        {
            int idx = Random.Range(0, specialItemPrefabs.Length);
            if (specialItemPrefabs[idx] != null)
            {
                Instantiate(specialItemPrefabs[idx], transform.position, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }
}