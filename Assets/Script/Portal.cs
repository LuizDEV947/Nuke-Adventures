using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    private bool playerPerto = false;

    public string nomeDaFase;

    void Update()
    {
        if (playerPerto && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene(nomeDaFase);
        }
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            playerPerto = true;
            Debug.Log("Aperte E para entrar no portal");
        }
    }

    private void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            playerPerto = false;
        }
    }
}