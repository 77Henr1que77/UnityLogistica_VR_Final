using UnityEngine;
using UnityEngine.EventSystems;

public class BotaoAndar : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public CharacterController controller;
    public Transform cameraVR;
    public float velocidade = 2f;

    private bool estaPressionando = false;
    private float gravidade = -9.81f;
    private float velocidadeVertical = 0f;

    void Update()
    {
        Vector3 movimento = Vector3.zero;

        if (estaPressionando)
        {
            Vector3 direcao = cameraVR.forward;
            direcao.y = 0;
            direcao.Normalize();

            movimento = direcao * velocidade;
        }

        if (controller.isGrounded && velocidadeVertical < 0)
        {
            velocidadeVertical = -1f;
        }

        velocidadeVertical += gravidade * Time.deltaTime;
        movimento.y = velocidadeVertical;

        controller.Move(movimento * Time.deltaTime);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        estaPressionando = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        estaPressionando = false;
    }
}