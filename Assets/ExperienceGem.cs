using UnityEngine;

public class ExperienceGem : MonoBehaviour
{
    public float expValue = 20f;
    public float pickupRadius = 2.8f;
    public float moveSpeed = 9f;
    public bool isMagnetized = false;

    private Transform playerTransform;
    private PlayerController playerController;

    private void Start()
    {
        if (PlayerController.Instance != null)
        {
            playerController = PlayerController.Instance;
            playerTransform = playerController.transform;
        }
        else
        {
            playerController = FindAnyObjectByType<PlayerController>();
            if (playerController != null) playerTransform = playerController.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        float currentRadius = playerController != null ? playerController.pickupRadius : pickupRadius;
        float dist = Vector2.Distance(transform.position, playerTransform.position);

        if (dist <= currentRadius || isMagnetized)
        {
            float currentSpeed = isMagnetized ? 14f : moveSpeed;
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, currentSpeed * Time.deltaTime);

            if (dist <= 0.35f)
            {
                Collect();
            }
        }
    }

    public void Magnetize()
    {
        isMagnetized = true;
        moveSpeed = 14f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (playerController != null)
        {
            playerController.GainExp(expValue);
        }
        Destroy(gameObject);
    }
}