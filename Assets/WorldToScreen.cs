using UnityEngine;

public class WorldToScreen : MonoBehaviour
{
    void Update()
    {
        // Chuyển đổi tọa độ World (3D) sang tọa độ màn hình (2D)
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

        // In ra Console để xem kết quả
        Debug.Log(screenPos);
    }
}