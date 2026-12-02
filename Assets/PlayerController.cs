using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private string enemyTag;
    [SerializeField] private Animator myAnimator;
    private string currentAnim = "";
    
    private void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
        myAnimator.Play("Idle");
    }
    void Update()
    {
        h = Input.GetAxis("Horizontal");
        if (h != 0)
        {

            ChangeAnimation("Run");
        }
        else
        {
            
            ChangeAnimation("Idle");
        }
        if (h > 0)
        {
            reversed = false;
        }
        else if (h < 0)
        {
            reversed = true;
        }
        gameObject.GetComponent<SpriteRenderer>().flipX = reversed;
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag(enemyTag))
        {
            SceneManager.LoadScene(2);
        }       
    }
    private void ChangeAnimation(string newstate)
    {
        if (currentAnim != newstate)
        {
            currentAnim = newstate;
            myAnimator.Play(newstate);
        }
    }
}
