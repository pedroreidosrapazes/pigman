using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(CharacterController))]
public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 5f;
    public float sensibilidadeMouse = 15f; 
    
    // VARIÁVEIS DE GRAVIDADE
    public float gravidade = -9.81f;    // Força da gravidade (igual à da Terra)
    private Vector3 velocidadeVertical = Vector3.zero; // Guarda a velocidade de queda

    public Transform cameraTransform; 
    private CharacterController movPersonagem;
    
    private float irotacaoX = 0f;

    void Start()
    {
        movPersonagem = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        
    
        Vector3 inputTeclado = Vector3.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) inputTeclado.x = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) inputTeclado.x = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) inputTeclado.z = -1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) inputTeclado.z = 1f;
        }

       
        float mouseX = 0f;
        float mouseY = 0f;
        if (Mouse.current != null)
        {
            mouseX = Mouse.current.delta.x.ReadValue() * sensibilidadeMouse * Time.deltaTime;
            mouseY = Mouse.current.delta.y.ReadValue() * sensibilidadeMouse * Time.deltaTime;
        }

        if (movPersonagem != null)
        {
            
            transform.Rotate(Vector3.up * mouseX);

            irotacaoX -= mouseY;
            irotacaoX = Mathf.Clamp(irotacaoX, -40f, 60f); 

            if (cameraTransform != null)
            {
                cameraTransform.localRotation = Quaternion.Euler(irotacaoX, 0f, 0f);
            }

          
            Vector3 direcaoMovimento = (transform.right * inputTeclado.x) + (transform.forward * inputTeclado.z);
            movPersonagem.Move(direcaoMovimento * Time.deltaTime * speed);

            if (movPersonagem.isGrounded && velocidadeVertical.y < 0)
            {
                velocidadeVertical.y = -2f;
            }
            else
            {
    
                velocidadeVertical.y += gravidade * Time.deltaTime;
            }

        
            movPersonagem.Move(velocidadeVertical * Time.deltaTime);
        }
    }
}