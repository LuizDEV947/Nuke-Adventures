using UnityEngine;

public class ResetObject : MonoBehaviour
{
    private Vector3 posicaoInicial;
    private Quaternion rotacaoInicial;

    private Rigidbody2D rb;

    void Start()
    {
        posicaoInicial = transform.position;
        rotacaoInicial = transform.rotation;

        rb = GetComponent<Rigidbody2D>();
    }

    public void Resetar()
    {
        // Desliga a física
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Para movimento
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Volta posição inicial
        transform.position = posicaoInicial;
        transform.rotation = rotacaoInicial;
    }
}