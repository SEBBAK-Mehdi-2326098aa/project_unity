using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterControllerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float rotationSpeed = 10f;

    [Header("Model Reference")]
    public Transform characterModel; // Référence au modèle 3D séparé

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Transform cameraTransform;

    public float groundCheckDistance = 0.2f;
    public LayerMask groundMask = 1;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;
        
        // Trouver automatiquement le modèle s'il n'est pas assigné
        if (characterModel == null)
        {
            // Chercher un enfant appelé "CharacterModel" ou le premier enfant avec MeshRenderer
            characterModel = transform.Find("CharacterModel");
            if (characterModel == null && transform.childCount > 0)
                characterModel = transform.GetChild(0);
        }
    }

    void Update()
    {
        CheckGrounded();

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = cameraTransform.forward * moveZ + cameraTransform.right * moveX;
        move.y = 0f;
        move.Normalize();

        // Appliquer le mouvement horizontal
        controller.Move(move * speed * Time.deltaTime);

        // Faire tourner uniquement le MODÈLE 3D (pas le GameObject parent)
        if (move != Vector3.zero && characterModel != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            characterModel.rotation = Quaternion.Slerp(characterModel.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }

        // Saut
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravité
        if (isGrounded)
        {
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    void CheckGrounded()
    {
        isGrounded = false;

        if (controller.isGrounded)
        {
            isGrounded = true;
        }
        else
        {
            RaycastHit hit;
            Vector3 rayStart = transform.position + controller.center;
            
            if (Physics.Raycast(rayStart, Vector3.down, out hit, 
                controller.height / 2 + groundCheckDistance, groundMask))
            {
                isGrounded = true;
                
                if (hit.distance < controller.height / 2 + 0.01f)
                {
                    controller.Move(Vector3.down * 0.01f);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        Gizmos.color = isGrounded ? Color.green : Color.red;
        Vector3 rayStart = transform.position + (controller != null ? controller.center : Vector3.up * 0.5f);
        float rayLength = (controller != null ? controller.height / 2 : 0.5f) + groundCheckDistance;
        Gizmos.DrawLine(rayStart, rayStart + Vector3.down * rayLength);
        Gizmos.DrawWireSphere(rayStart + Vector3.down * rayLength, 0.1f);
    }
}