using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [Header("Chỉ số cơ bản")]
    public float moveSpeed = 5f;
    public float pickupRadius = 2.8f;
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Kỹ năng Lướt (Dash)")]
    public float dashSpeed = 16f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 2f;
    public Slider dashCooldownSlider;
    private bool isDashing = false;
    private float dashCooldownTimer = 0f;

    [Header("Cấp độ & Kinh nghiệm")]
    public int level = 1;
    public float currentExp = 0f;
    public float expToNextLevel = 100f;
    public float expGrowthMultiplier = 1.25f;

    [Header("Thống kê chiến đấu")]
    public int killCount = 0;
    public int score = 0;

    [Header("Giao diện (UI)")]
    public Slider worldHealthSlider;
    public Slider expBarSlider;
    public Text levelText;
    public Text killScoreText;
    public GameObject gameOverPanel;
    public Text gameOverSummaryText;

    [Header("Bảng Tạm Dừng (Pause Menu)")]
    public GameObject pausePanel;
    public Text pauseStatsText;

    [Header("Bất tử tạm thời khi nhận sát thương")]
    public float invincibilityDuration = 0.5f;
    private float invincibilityTimer = 0f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    private Vector2 lastMoveDir = Vector2.down;
    private bool isDead = false;
    private bool isPaused = false;
    private float survivalTimer = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        currentExp = 0f;
        killCount = 0;
        score = 0;
        survivalTimer = 0f;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        UpdateAllUI();
    }

    private void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (UpgradeManager.Instance != null && UpgradeManager.Instance.upgradePanel != null && UpgradeManager.Instance.upgradePanel.activeSelf)
                return;

            TogglePause();
        }

        if (isPaused) return;

        survivalTimer += Time.deltaTime;

        if (invincibilityTimer > 0f) invincibilityTimer -= Time.deltaTime;
        if (dashCooldownTimer > 0f) dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownSlider != null)
        {
            dashCooldownSlider.maxValue = dashCooldown;
            dashCooldownSlider.value = Mathf.Clamp(dashCooldown - dashCooldownTimer, 0f, dashCooldown);
        }

        if (!isDashing)
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            moveInput.Normalize();

            if (moveInput.sqrMagnitude > 0.01f)
            {
                lastMoveDir = moveInput;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && dashCooldownTimer <= 0f && !isDashing)
        {
            StartCoroutine(DashCoroutine());
        }

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (isDead || isPaused || rb == null) return;

        if (isDashing)
            rb.linearVelocity = lastMoveDir * dashSpeed;
        else
            rb.linearVelocity = moveInput * moveSpeed;
    }

    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        if (SoundManager.Instance != null) SoundManager.Instance.PlayDash();

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 0.45f;
            spriteRenderer.color = c;
        }

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }
    }

    private void UpdateAnimation()
    {
        if (anim == null) return;
        anim.SetFloat("MoveX", lastMoveDir.x);
        anim.SetFloat("MoveY", lastMoveDir.y);
        anim.SetBool("IsMoving", moveInput.sqrMagnitude > 0.01f);
    }

    public void GainExp(float amount)
    {
        if (isDead) return;

        currentExp += amount;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayExp();

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
        }

        UpdateExpUI();
    }

    private void LevelUp()
    {
        level++;
        expToNextLevel = Mathf.Round(expToNextLevel * expGrowthMultiplier);

        if (SoundManager.Instance != null) SoundManager.Instance.PlayLevelUp();
        UpdateExpUI();

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ShowUpgradeOptions();
        }
    }

    public void AddScore(int points)
    {
        if (isDead) return;

        killCount++;
        score += points;
        UpdateScoreUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || isDashing || invincibilityTimer > 0f) return;

        currentHealth -= damage;
        invincibilityTimer = invincibilityDuration;

        if (SoundManager.Instance != null) SoundManager.Instance.PlayHit();
        UpdateHealthUI();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            UpdateHealthUI();
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthUI();
    }

    public void UpdateAllUI()
    {
        UpdateHealthUI();
        UpdateExpUI();
        UpdateScoreUI();
    }

    public void UpdateHealthUI()
    {
        if (worldHealthSlider != null)
        {
            worldHealthSlider.maxValue = maxHealth;
            worldHealthSlider.value = currentHealth;
        }
    }

    public void UpdateExpUI()
    {
        if (expBarSlider != null)
        {
            expBarSlider.minValue = 0f;
            expBarSlider.maxValue = expToNextLevel;
            expBarSlider.value = currentExp;
        }

        if (levelText != null)
        {
            levelText.text = $"LV {level}";
        }
    }

    public void UpdateScoreUI()
    {
        if (killScoreText != null)
        {
            killScoreText.text = $"Tiêu diệt: {killCount} | Điểm: {score}";
        }
    }

    public void TogglePause()
    {
        if (isDead) return;

        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);

        if (isPaused)
        {
            Time.timeScale = 0f;
            UpdatePauseStats();
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void UpdatePauseStats()
    {
        if (pauseStatsText == null) return;

        AutoWeapon autoWeapon = GetComponent<AutoWeapon>();
        OrbitWeapon orbitWeapon = GetComponent<OrbitWeapon>();

        float dmg = autoWeapon != null ? autoWeapon.damage : 0f;
        float fireRate = autoWeapon != null ? autoWeapon.fireRate : 0f;
        int projCount = autoWeapon != null ? autoWeapon.projectileCount : 1;
        int pierce = autoWeapon != null ? autoWeapon.pierceCount : 0;
        float crit = autoWeapon != null ? autoWeapon.critChance * 100f : 0f;
        int orbitCount = orbitWeapon != null ? orbitWeapon.transform.childCount : 0;

        pauseStatsText.text =
            $"Máu tối đa: {Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}\n" +
            $"Sát thương đạn: {dmg:F1}\n" +
            $"Tốc độ bắn: {fireRate:F2} phát/s\n" +
            $"Số tia đạn: {projCount} (Xuyên: {pierce})\n" +
            $"Tỉ lệ chí mạng: {crit:F0}%\n" +
            $"Phi tiêu hộ thân: {orbitCount}\n" +
            $"Tốc độ chạy: {moveSpeed:F1}\n" +
            $"Hồi chiêu Lướt: {dashCooldown:F2}s";
    }

    private void Die()
    {
        isDead = true;
        Time.timeScale = 0f;

        float elapsedTime = survivalTimer;
        int bestScore = PlayerPrefs.GetInt("HighScore", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        bool isNewRecord = false;
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("HighScore", bestScore);
            isNewRecord = true;
        }
        if (elapsedTime > bestTime)
        {
            bestTime = elapsedTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
            isNewRecord = true;
        }
        PlayerPrefs.Save();

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverSummaryText != null)
        {
            string recordTag = isNewRecord ? " (KỶ LỤC MỚI!)" : "";
            gameOverSummaryText.text =
                $"Cấp độ đạt được: {level}\n" +
                $"Quái tiêu diệt: {killCount}\n" +
                $"Điểm trận này: {score}{recordTag}\n" +
                $"Thời gian sống sót: {Mathf.FloorToInt(elapsedTime)}s\n" +
                $"Kỷ lục cao nhất: {bestScore} điểm ({Mathf.FloorToInt(bestTime)}s)";
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}