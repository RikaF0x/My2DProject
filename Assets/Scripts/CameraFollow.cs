using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2f, -10f);
    public float smoothSpeed = 5f;
    private void LateUpdate()
    {
        if (target != null)
        {
            Vector3 myTgPos = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, myTgPos, smoothSpeed * Time.deltaTime);
        }
    }
}
