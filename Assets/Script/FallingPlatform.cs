using UnityEngine;
using System.Collections;

public class PlataformaCai : MonoBehaviour
{
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Cair());
        }
    }

    IEnumerator Cair()
    {
        yield return new WaitForSeconds(0.3f);

        rb.bodyType = RigidbodyType2D.Dynamic;

        Destroy(gameObject, 2);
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