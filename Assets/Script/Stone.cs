using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PedraMata : MonoBehaviour
{
    private bool matou = false;

    private Rigidbody2D rb;
    private Vector3 posInicial;
    private Quaternion rotInicial;
    private RigidbodyType2D tipoInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // salva estado inicial
        posInicial = transform.position;
        rotInicial = transform.rotation;
        tipoInicial = rb.bodyType;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (matou) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // se o player foi atingido de cima (pedra veio de cima)
            if (contact.normal.y > 0.5f)
            {
                matou = true;

                collision.gameObject.SetActive(false);
                StartCoroutine(Reiniciar());
                return;
            }
        }
    }

    IEnumerator Reiniciar()
    {
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // garante reset caso a pedra NÃO seja recriada corretamente
    void OnEnable()
    {
        if (rb == null) return;

        rb.bodyType = tipoInicial;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = posInicial;
        transform.rotation = rotInicial;

        matou = false;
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