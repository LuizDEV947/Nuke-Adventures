using UnityEngine;

public class BossHead : MonoBehaviour
{
    public Boss boss;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        // Posição do jogador
        float playerY = collision.transform.position.y;

        // Posição da cabeça
        float headY = transform.position.y;

        // Verifica se o jogador está acima da cabeça
        if (playerY > headY)
        {
            boss.TakeDamage();

            // Faz o jogador quicar
            Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                playerRb.linearVelocity = new Vector2(
                    playerRb.linearVelocity.x,
                    8f
                );
            }
        }
    }
}
