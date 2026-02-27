using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement;

public class CapsulePlayerController : MonoBehaviour
{
    public CharacterController controller;
    public Transform capsuleMesh; 

    [Header("Movimiento")]
    public float jumpHeight = 2f;
    public float gravity = -20f;

    [Header("Agachado (Tecla S)")]
    public float standingHeight = 2f;
    public float crouchHeight = 1f;
    public float transitionSpeed = 12f;

    private Vector3 velocity;
    private bool isGrounded;

    void Update()
    {
        
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        //Salto con "W" 
        if (Keyboard.current.wKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        
        HandleCrouch();

        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleCrouch()
    {
        
        bool isSKeyPressed = Keyboard.current.sKey.isPressed;
        float targetHeight = isSKeyPressed ? crouchHeight : standingHeight;

        
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * transitionSpeed);

        float currentCenterY = controller.height / 2f;
        controller.center = new Vector3(0, currentCenterY, 0);

        float scaleY = controller.height / standingHeight;
        capsuleMesh.localScale = new Vector3(1f, scaleY, 1f);

        capsuleMesh.localPosition = new Vector3(0, currentCenterY, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            ReiniciarJuego();
        }
    }

    void ReiniciarJuego()
    {
        
        string nombreEscena = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(nombreEscena);
    }
}