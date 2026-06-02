using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Сюда перетащим паука в Инспекторе
    public Vector3 offset = new Vector3(0, 3, -5); // На каком расстоянии летит камера

    void LateUpdate() // LateUpdate лучше подходит для камер
    {
        if (target != null)
        {
            // Камера просто следует за позицией паука с учетом отступа
            transform.position = target.position + offset;
            // Камера всегда смотрит на паука
            transform.LookAt(target);
        }
    }
}