using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public Color[] colors;
    public Material baseMaterial;
    private Renderer playerRenderer;
    private int colorIndex = 0;
    private Color currentColor;


    public GameObject bulletPrefab;
    public Transform bulletPosition;
    public float shootInterval = 1f;
    public float bulletSpeed = 10f;

    public float rotationSpeed = 5f;
    public float detectionRadius = 10f;

    private float shootTimer;
    private GameObject nearestEnemy;

    void Start()
    {
        playerRenderer = GetComponent<Renderer>();
        if (playerRenderer == null)
        {
            playerRenderer = GetComponentInChildren<Renderer>();
        }

        if (playerRenderer == null)
        {
            Debug.LogError("No Renderer found on Player!");
            return;
        }


        if (baseMaterial != null)
        {
            playerRenderer.material = new Material(baseMaterial);
        }


        if (colors.Length > 0)
        {
            currentColor = colors[0];
            playerRenderer.material.color = currentColor;
        }

        shootTimer = shootInterval;
    }

    void Update()
    {
        if (playerRenderer == null) return;

        //just use spacebar since mouse is kinda weird mayb IDK
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ColorChanger();
        }


        FindNearestEnemy();
        if (nearestEnemy != null)
        {
            RotateTowardsEnemy();
        }


        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootInterval;
        }
    }

    void ColorChanger()
    {
        if (colors.Length == 0) return;

        colorIndex = (colorIndex + 1) % colors.Length;
        currentColor = colors[colorIndex];
        playerRenderer.material.color = currentColor;
    }

    void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = Mathf.Infinity;
        nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= detectionRadius && distance < closestDistance)
                {
                    closestDistance = distance;
                    nearestEnemy = enemy;
                }
            }
        }
    }

    void RotateTowardsEnemy()
    {
        Vector3 direction = (nearestEnemy.transform.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || bulletPosition == null) return;

        GameObject newBullet = Instantiate(bulletPrefab, bulletPosition.position, bulletPosition.rotation);

        BulletController bulletController = newBullet.GetComponent<BulletController>();
        if (bulletController != null)
        {
            bulletController.SetSpeed(bulletSpeed);
            bulletController.SetColor(currentColor);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Game Over! Enemy reached player.");
            //good enough lmfaooo
            Time.timeScale = 0f;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}