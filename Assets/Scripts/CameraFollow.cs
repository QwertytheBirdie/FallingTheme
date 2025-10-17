using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offsetY = 2f;

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 newPos = transform.position;
            newPos.y = player.position.y - offsetY;
            transform.position = newPos;
        }
    }
}

