using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower = 20;  
    private Animator anim;
    private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask wallLayer;
    private float wallJumpCooldown;
    private float horizontalInput;
    private Vector3 lastPosition;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        lastPosition = transform.position;  
    }

    private void Update()
    {
       // horizontalInput = Input.GetAxis("Horizontal");//

        
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(3, 3, 3);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-3, 3, 3);

       
       // if (Input.GetKey(KeyCode.Space) && isGrounded())
         //   Jump();

        
        anim.SetBool("Running", horizontalInput != 0);
        anim.SetBool("Grounded", isGrounded());
        anim.SetBool("Falling", CheckFalling());
        anim.SetBool("onWall", onWall());

      
        if (wallJumpCooldown > 0.2f)
        {
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

            if (onWall() && !isGrounded())
            {
                body.gravityScale = 0.0f;
                body.velocity = Vector2.zero;
            }
            else
                body.gravityScale = 7f;

           // if (Input.GetKey(KeyCode.Space))
               // Jump();
        }
        else
            wallJumpCooldown += Time.deltaTime;

     
        lastPosition = transform.position;
    }

    private void Jump()
    {
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);
            anim.SetTrigger("Jump");
        }
        else if (onWall() && !isGrounded())
        {
            if (horizontalInput == 0)
            {
                float flip = Mathf.Sign(transform.localScale.x) * -1;
                body.velocity = new Vector2(Mathf.Sign(transform.localScale.x) * 15, 0);
                transform.localScale = new Vector3(flip * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 3, 6);

            wallJumpCooldown = 0;
        }
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.15f, wallLayer);
        return raycastHit.collider != null;
    }

    private bool CheckFalling()
    {
        return body.velocity.y < 0;
    }

    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall();
    }

    
    public Vector3 GetLastMovementDirection()
    {
        return (transform.position - lastPosition).normalized;
    }
    public void MoveLeft()
    {
        horizontalInput = -1;
    }

    public void MoveRight()
    {
        horizontalInput = 1;
    }

    public void StopMoving()
    {
        horizontalInput = 0;
    }
    public void PerformJump()
    {
        
        if (isGrounded() || (onWall() && !isGrounded()))
        {
            Jump();
        }
    }

}
