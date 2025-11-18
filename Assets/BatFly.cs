using UnityEngine;

public class BatFly : StateMachineBehaviour
{
    public float speed = 5f;
    public float attackRange = 1f;

    Transform player;
    Rigidbody2D rb;
    Bat bat;

    private bool isAttack = false;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = animator.GetComponent<Rigidbody2D>();
        bat = animator.GetComponent<Bat>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (bat.getAttack()) {
            bat.LookAtPlayer();
            Vector2 target = new Vector2(player.position.x, player.position.y);
            Vector2 newPos = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
            rb.MovePosition(newPos); 

            if (Vector2.Distance(player.position, rb.position) <= attackRange) {
                animator.SetTrigger("Attack");
                isAttack = true;
            }

            if (isAttack) {
                avoidPlayer();
                if (Vector2.Distance(player.position, rb.position) > attackRange + 4f) {
                    isAttack = false;
                }
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Attack");
    }

    private void avoidPlayer() {
        Vector2 dest = new Vector2(rb.position.x - 4f, rb.position.y + 4f);
        Vector2 newPos = Vector2.MoveTowards(rb.position, dest, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }
}
