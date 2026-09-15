using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Range(0f, 1f)]
    public float velocidade = 0.5f;

    private Transform cameraTransform;
    private Vector3 ultimaPosicaoCamera;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        ultimaPosicaoCamera = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 movimento = cameraTransform.position - ultimaPosicaoCamera;

        transform.position += movimento * velocidade;

        ultimaPosicaoCamera = cameraTransform.position;
    }
}
