using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    private bool collected = false;

    // Moeda com Is Trigger = true
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    // Moeda com Is Trigger = false
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (collected) return;

        collected = true;

        Debug.Log("Moeda coletada! Valor: " + value);

        Destroy(gameObject);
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