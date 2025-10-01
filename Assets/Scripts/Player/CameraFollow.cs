using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Настройки камеры")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 0.05f;
    [SerializeField] private Vector3 offset;

    [Header("Bounds")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Vector3 velocity = Vector3.zero;


    void LateUpdate()
    {
        if (!target)
        {
            Debug.LogWarning("Цель камеры не назначена");
            return;
        }

        Vector3 desiredPos = target.position + offset;
        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothSpeed * Time.deltaTime);

        if (useBounds)
        {
            smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, minBounds.x, maxBounds.x);

        }

        smoothedPosition.z = transform.position.z;
        transform.position = smoothedPosition;
    }

    public void SetCameraBounds(Vector2 newMinBounds, Vector2 newMaxBounds)
    {
        minBounds = newMinBounds;
        maxBounds = newMaxBounds;
        useBounds = true;
    }
}
