using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorScript : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask dragMask;
    [SerializeField] private Rigidbody2D dragPoint;
    private FixedJoint2D currentJoint;
    private void OnMouseDown()
    {
        
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Ray myray = mainCamera.ScreenPointToRay(mouseWorldPos);

        // Пускаем луч в точку клика (нулевой длины, чисто в позицию курсора)
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0f, dragMask);
        if (hit.collider != null && hit.rigidbody != null)
        {
            dragPoint.transform.position = hit.point;
            currentJoint = dragPoint.gameObject.AddComponent<FixedJoint2D>();
            currentJoint.connectedBody = hit.rigidbody;
            currentJoint.connectedAnchor = hit.rigidbody.transform.InverseTransformPoint(hit.point);
            currentJoint.breakForce = 1000f;
        }
    }

    private void OnMouseUp()
    {
        if (currentJoint != null)
        {
            Destroy(currentJoint);
            currentJoint = null;
        }
    }
    
    private void FixedUpdate()
    {
        if (currentJoint != null)
        {
            
            Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            // Плавно двигаем якорь через физический движок
            dragPoint.transform.position = mouseWorldPos;
        }
    }
}
