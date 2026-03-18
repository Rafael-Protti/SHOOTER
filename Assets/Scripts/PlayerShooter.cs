using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public float velocidade = 10;
    public float sensibilidade = 0.10f;

    public Camera camera;

    float rotacaoX;

    Rigidbody rb;

    InputAction move;
    InputAction look;
    InputAction attack;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        move = InputSystem.actions.FindAction("Move");
        look = InputSystem.actions.FindAction("Look");
        attack = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        Vector2 direcao = move.ReadValue<Vector2>();
        Vector3 movimento = transform.right * direcao.x + transform.forward * direcao.y;
        rb.linearVelocity = new Vector3(movimento.x * velocidade, rb.linearVelocity.y, movimento.z * velocidade);

        Vector2 direcaoCamera = look.ReadValue<Vector2>();
        float mouseX = direcaoCamera.x * sensibilidade;
        float mouseY = direcaoCamera.y * sensibilidade;

        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f);
        camera.transform.localRotation = Quaternion.Euler(rotacaoX, 0, 0);

        transform.Rotate(Vector3.up * mouseX);

    }
}

