using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator animator; 

    [Header("Player Settings")]
    [SerializeField] float speed;
    [SerializeField] float jumpingPower;

    [Header("Grounding")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheck;

    private float horizontal;
    private bool isAttacking;
    private bool isDefending;
    private bool facingRight = true; 

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
    }

    #region PLAYER_CONTROLS
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;

        if (horizontal > 0 && !facingRight)
            Flip();
        else if (horizontal < 0 && facingRight)
            Flip();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            animator.SetTrigger("Jump");
        }
    }

    public void Defend(InputAction.CallbackContext context) { 
        if (context.performed)
        {
            isDefending = true;
            animator.SetTrigger("Defend");
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCapsule(
            groundCheck.position,
            new Vector2(1f, 0.1f),
            CapsuleDirection2D.Horizontal,
            0,
            groundLayer
        );
    }

    // Hàm này được gọi bởi Animation Event cuối clip Defend
    public void EndDefend()
    {
        isDefending = false;

        // Quay về Idle ngay khi hết defend
        animator.ResetTrigger("Defend");
        animator.SetFloat("Speed", 0);
    }

    // Hàm lật hướng nhân vật
    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1; // Đổi hướng
        transform.localScale = scale;
    }
    #endregion
}
