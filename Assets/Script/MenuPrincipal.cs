using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public GameObject painelOpcoes;
    public Image fadePanel;

    public void Jogar()
    {
        SceneManager.LoadScene("Level1");
    }

    public void AbrirOpcoes()
    {
        painelOpcoes.SetActive(true);
    }

    public void FecharOpcoes()
    {
        painelOpcoes.SetActive(false);
    }

    public void Sair()
    {
        StartCoroutine(FadeESair());
    }

    IEnumerator FadeESair()
    {
        float tempo = 1f;
        float t = 0;

        while (t < tempo)
        {
            t += Time.deltaTime;

            Color cor = fadePanel.color;
            cor.a = Mathf.Lerp(0, 1, t / tempo);
            fadePanel.color = cor;

            yield return null;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}