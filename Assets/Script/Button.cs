using UnityEngine;

public class TrapButton : MonoBehaviour
{
    public Trap trap;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            trap.Activate();
        }
    }
}