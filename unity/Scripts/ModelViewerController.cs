using UnityEngine;

public class ModelViewerController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Orbit")]
    [SerializeField] private float orbitSpeed = 0.2f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 80f;

    [Header("Zoom")]
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private float zoomSpeed = 0.02f;

    private float yaw;
    private float pitch = 15f;
    private float distance = 5f;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        HandleTouchOrbit();
        HandleTouchZoom();

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }

    private void HandleTouchOrbit()
    {
        if (Input.touchCount != 1)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Moved)
        {
            return;
        }

        Vector2 delta = touch.deltaPosition;
        yaw += delta.x * orbitSpeed;
        pitch -= delta.y * orbitSpeed;
    }

    private void HandleTouchZoom()
    {
        if (Input.touchCount != 2)
        {
            return;
        }

        Touch t0 = Input.GetTouch(0);
        Touch t1 = Input.GetTouch(1);

        Vector2 prev0 = t0.position - t0.deltaPosition;
        Vector2 prev1 = t1.position - t1.deltaPosition;

        float prevDistance = Vector2.Distance(prev0, prev1);
        float currentDistance = Vector2.Distance(t0.position, t1.position);
        float delta = currentDistance - prevDistance;

        distance -= delta * zoomSpeed;
    }
}
