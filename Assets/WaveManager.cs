using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Cấu hình Ải & Thời gian")]
    public int currentStage = 1;
    public float stageDuration = 60f;
    public float spawnInterval = 1.5f;
    public float spawnRadius = 11f;

    [Header("Prefab Quái vật")]
    public GameObject normalEnemyPrefab;
    public GameObject eliteEnemyPrefab;
    public GameObject bossEnemyPrefab;

    [Header("Giao diện Ải & Cảnh báo Boss")]
    public Text stageInfoText;
    public Text bossWarningText;

    private float stageTimer;
    private float spawnTimer;
    private bool bossSpawnedInStage = false;

    private void Awake()
    {
        Instance = this;
        if (bossWarningText != null)
        {
            bossWarningText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        stageTimer = stageDuration;
        UpdateStageUI();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || PlayerController.Instance == null) return;

        stageTimer -= Time.deltaTime;

        if (stageTimer <= 1f && !bossSpawnedInStage)
        {
            bossSpawnedInStage = true;
            SpawnBoss();
        }

        if (stageTimer <= 0f)
        {
            NextStage();
        }

        spawnTimer += Time.deltaTime;
        float currentInterval = Mathf.Max(0.35f, spawnInterval - (currentStage - 1) * 0.12f);
        if (spawnTimer >= currentInterval)
        {
            spawnTimer = 0f;
            SpawnWaveEnemy();
        }

        UpdateStageUI();
    }

    private void NextStage()
    {
        currentStage++;
        stageTimer = stageDuration;
        bossSpawnedInStage = false;
    }

    private void SpawnWaveEnemy()
    {
        GameObject prefabToSpawn = normalEnemyPrefab;

        if (currentStage >= 2 && eliteEnemyPrefab != null && Random.value < 0.25f)
        {
            prefabToSpawn = eliteEnemyPrefab;
        }

        SpawnEnemy(prefabToSpawn);
    }

    private void SpawnBoss()
    {
        if (bossEnemyPrefab != null)
        {
            SpawnEnemy(bossEnemyPrefab);
        }

        if (bossWarningText != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowBossWarning());
        }
    }

    private IEnumerator ShowBossWarning()
    {
        bossWarningText.text = $"CẢNH BÁO: BOSS ẢI {currentStage} XUẤT HIỆN!";
        bossWarningText.gameObject.SetActive(true);

        for (int i = 0; i < 6; i++)
        {
            bossWarningText.enabled = (i % 2 == 0);
            yield return new WaitForSeconds(0.4f);
        }

        bossWarningText.enabled = true;
        bossWarningText.gameObject.SetActive(false);
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null || PlayerController.Instance == null) return;

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        if (randomDir == Vector2.zero) randomDir = Vector2.up;

        Vector3 spawnPos = PlayerController.Instance.transform.position + (Vector3)(randomDir * spawnRadius);
        GameObject enemyObj = Instantiate(prefab, spawnPos, Quaternion.identity);

        EnemyController enemy = enemyObj.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.ApplyStageScaling(currentStage);
        }
    }

    private void UpdateStageUI()
    {
        if (stageInfoText != null)
        {
            int secondsLeft = Mathf.CeilToInt(Mathf.Max(0f, stageTimer));
            stageInfoText.text = $"Ải {currentStage} | Thời gian: {secondsLeft}s";
        }
    }
}