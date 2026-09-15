using UnityEngine;

public class Chest : MonoBehaviour
{
    public GameObject coinPrefab;
    public int coinAmount = 5;

    private Animator animator;
    private bool activated = false;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

private void OnTriggerEnter2D(Collider2D other)
    {

        if (activated) return;

        if (other.CompareTag("Player"))
        {

            activated = true;
            animator.SetTrigger("Open");

            for (int i = 0; i < coinAmount; i++)
            {
                GameObject coin = Instantiate(
                    coinPrefab,
                    transform.position + Vector3.up * 0.3f,
                    Quaternion.identity
                );

                Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();

                float forceX = Random.Range(-3f, 3f);
                float forceY = Random.Range(5f, 8f);

                rb.AddForce(
                    new Vector2(forceX, forceY),
                    ForceMode2D.Impulse
                );
            }
        }
    }

    public class ResetObject : MonoBehaviour
    {
        Vector3 posicaoInicial;

        void Start()
        {
            posicaoInicial = transform.position;
        }

        public void Resetar()
        {
            transform.position = posicaoInicial;
        }
    }
}