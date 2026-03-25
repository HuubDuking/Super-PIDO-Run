using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform target;      // The object to follow (e.g., your player)
    public Vector3 offset;        // Optional offset from the player

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = new Vector3(desiredPosition.x, desiredPosition.y, -10f);
    }
}
