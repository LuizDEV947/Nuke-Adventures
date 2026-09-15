using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 8f;

    public int damage = 1;

    private Vector2 direction;


    public void Initialize(Vector2 dir)
    {
        direction = dir;
    }


    void Update()
    {
        transform.position +=
            (Vector3)(direction * speed * Time.deltaTime);
    }


    void Start()
    {
        Destroy(gameObject, 5f);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player =
            other.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);
            }

            Destroy(gameObject);
        }


        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}