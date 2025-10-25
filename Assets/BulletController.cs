using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float lifeTime = 4f;
    public Material baseMaterial;
    private float timer;
    private Color bulletColor;
    private float speed = 10f;
    private Renderer bulletRenderer;

    void Start()
    {
        timer = lifeTime;
        bulletRenderer = GetComponent<Renderer>();

        //fix this bruh it keeps buggin out from the damn material issues
        if (bulletRenderer != null && baseMaterial != null)
        {
            bulletRenderer.material = new Material(baseMaterial);
            bulletRenderer.material.color = bulletColor;
        }
    }

    void Update()
    {

        transform.Translate(Vector3.forward * speed * Time.deltaTime);

    //consider respawning bullets from a different source????
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void SetColor(Color newColor)
    {
        bulletColor = newColor;


        if (bulletRenderer != null)
        {
            bulletRenderer.material.color = bulletColor;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();

            if (enemy != null)
            {
                Color enemyColor = enemy.GetColor();


                if (bulletColor == enemyColor)
                {

                    Destroy(other.gameObject);
                    Destroy(gameObject);
                }
                else
                {

                    Destroy(gameObject);
                }
            }
        }
        else if (!other.CompareTag("Player") && !other.CompareTag("Bullet"))
        {

            Destroy(gameObject);
        }
    }
}