using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PassarDeFase : MonoBehaviour
{
    public string proximaCena;
    public Animator animator;

    private bool passandoDeFase = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !passandoDeFase)
        {
            passandoDeFase = true;
            StartCoroutine(TrocarDeCena());
        }
    }

    IEnumerator TrocarDeCena()
    {
        // Começa a animação de fade
        animator.SetTrigger("FadeIn");

        // Espera a animação terminar
        yield return new WaitForSeconds(1f);

        // Carrega a próxima cena
        SceneManager.LoadScene(proximaCena);
    }
}
