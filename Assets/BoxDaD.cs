using UnityEngine;
using UnityEngine.InputSystem;

public class BoxDaD : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D cr;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnMouseDrag()
    {
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        rb.MovePosition(mouseWorldPos);
        transform.position = rb.position;
        
    }
    
}
