using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // Le joueur à suivre
    public float distance = 5f;    // Distance derrière le joueur
    public float height = 2f;      // Hauteur de la caméra
    public float rotationSpeed = 5f;  // Vitesse de rotation autour du joueur
    public float smoothSpeed = 5f;    // Lissage du mouvement

    private float currentRotationAngle = 0f;
    private Vector3 cameraOffset;

    void LateUpdate()
    {
        if (target == null) return;

        // Rotation autour du joueur avec clic droit
        if (Input.GetMouseButton(1)) // Clic droit
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            currentRotationAngle += horizontal;
        }

        // Calcul de la position basée uniquement sur la rotation de la caméra
        // NE PAS utiliser target.forward pour éviter la boucle de rotation
        Quaternion rotation = Quaternion.Euler(0f, currentRotationAngle, 0f);
        Vector3 rotatedOffset = rotation * Vector3.back * distance;
        
        // Position désirée avec hauteur
        Vector3 desiredPosition = target.position + rotatedOffset + Vector3.up * height;

        // Lissage du mouvement
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        // Regarder légèrement au-dessus du joueur pour une vue plus naturelle
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}