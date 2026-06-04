using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public float offsetX = 3f;
    public float fixedY = 2.89f;

    [Header("Límites de cámara")]
    public float minX = -8f;
    public float maxX = 50f;

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = target.position.x + offsetX;

        targetX = Mathf.Clamp(targetX, minX, maxX);

        transform.position = new Vector3(
            targetX,
            fixedY,
            -10f
        );
    }
}