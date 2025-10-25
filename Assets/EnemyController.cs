using UnityEngine;

public class EnemyController : MonoBehaviour
{

    public float speed = 3f;
    public float stoppingDistance = 1f;


    public Color[] possibleColors;
    public Material baseMaterial;

    private Transform player;
    private Renderer enemyRenderer;
    private Color enemyColor;

    void Start()
    {

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        enemyRenderer = GetComponent<Renderer>();


        if (enemyRenderer != null && baseMaterial != null)
        {
            enemyRenderer.material = new Material(baseMaterial);
        }


        if (possibleColors != null && possibleColors.Length > 0)
        {
            int randomIndex = Random.Range(0, possibleColors.Length);
            enemyColor = possibleColors[randomIndex];

            if (enemyRenderer != null)
            {
                enemyRenderer.material.color = enemyColor;
            }
        }
    }

    void Update()
    {

        if (player != null)
        {
            MoveTowardsPlayer();
        }
        else
        {

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    void MoveTowardsPlayer()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stoppingDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }
    }

    public Color GetColor()
    {
        return enemyColor;
    }
}