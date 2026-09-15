using UnityEngine;

public class Trap : MonoBehaviour
{
    private bool activated = false;


    public void Activate()
    {
        activated = true;

        Debug.Log("Armadilha ativada!");
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Entrou no trigger: " + other.name);


        if (!activated)
            return;


        Boss boss = other.GetComponentInParent<Boss>();


        if (boss != null)
        {
            Debug.Log("BOSS PEGOU A ARMADILHA!");

            boss.Stun();

            activated = false;
        }
    }
}