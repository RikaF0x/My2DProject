using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float Jump;
    private float h = 0;
    private Rigidbody2D myBody;
    private bool _isGrounded;
    private bool reversed = false;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask myLayerMask;
    
    private void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        h = Input.GetAxis("Horizontal");
        if (h > 0)
        {
            reversed = false;
        }
        else if (h < 0)
        {
            reversed = true;
        }
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            myBody.AddForce(Vector2.up * Jump, ForceMode2D.Impulse);
        }
    }

    void FixedUpdate()
    {
        myBody.linearVelocityX = h * moveSpeed * Time.fixedDeltaTime;
        
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, myLayerMask);
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
    }
    
}
