using UnityEngine;

public class PedraTrigger : MonoBehaviour
{
    public Rigidbody2D pedra;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            pedra.bodyType = RigidbodyType2D.Dynamic;
        }
    }

}