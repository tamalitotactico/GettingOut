using UnityEngine;

public class ParallaxFollow : MonoBehaviour
{
    [Header("Configuración del Parallax")]
    [Range(0f, 1f)]
    public float parallaxStrength = 0.5f;

    public bool followX = true;
    public bool followY = false;

    [Tooltip("Si está activo, se usa la posición inicial como offset base")]
    public bool useInitialOffset = true;

    public enum FollowTarget { Player, Camera, Custom }

    [Header("Objeto a seguir")]
    public FollowTarget targetType = FollowTarget.Player;
    public Transform customTarget; // Si targetType = Custom, se usará este

    private Vector3 initialPosition;
    private Transform followTransform;

    void Start()
    {
        initialPosition = transform.position;
        UpdateFollowTarget();
    }

    void LateUpdate()
    {
        if (followTransform == null)
        {
            UpdateFollowTarget();
            if (followTransform == null) return;
        }

        Vector3 delta = followTransform.position;
        Vector3 offset = new Vector3(
            followX ? delta.x * parallaxStrength : 0f,
            followY ? delta.y * parallaxStrength : 0f,
            0f
        );

        transform.position = (useInitialOffset ? initialPosition : Vector3.zero) + offset;
    }

    public void UpdateFollowTarget()
    {
        switch (targetType)
        {
            case FollowTarget.Player:
                if (PlayerController.Instance != null)
                    followTransform = PlayerController.Instance.transform;
                break;

            case FollowTarget.Camera:
                if (Camera.main != null)
                    followTransform = Camera.main.transform;
                break;

            case FollowTarget.Custom:
                followTransform = customTarget;
                break;
        }

        if (followTransform == null)
            Debug.LogWarning($"No se encontró el objetivo para seguir: {targetType}");
    }
}
