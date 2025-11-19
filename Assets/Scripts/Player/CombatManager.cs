using UnityEngine;
using UnityEngine.InputSystem;

public class CombatManager : MonoBehaviour
{
    public static CombatManager instance;

    [Header("Attack Settings")]
    [SerializeField] Animator animator;
    [SerializeField] Transform attackPoint;
    [SerializeField] LayerMask enemyLayers;
    [SerializeField] float attackRange = 0.5f;
    [SerializeField] int attackDamage = 10;
    [SerializeField] float attackRate = 2f; // số lần tấn công mỗi giây

    private float nextAttackTime = 0f;

    [Header("Input Combo Control")]
    public bool canReceiveInput;
    public bool inputReceived;

    private void Awake()
    {
        instance = this;
    }

    // Gọi khi nhận input từ Input System
    public void Attack(InputAction.CallbackContext context)
    {
        // Chỉ xử lý khi người chơi vừa "performed" (ấn xong phím)
        if (context.performed)
        {
            if (Time.time >= nextAttackTime)
            {
                if (canReceiveInput)
                {
                    inputReceived = true;
                    canReceiveInput = false;
                }

                PerformAttack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    private void PerformAttack()
    {

        // Phát hiện enemy trong vùng tấn công
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            // Kiểm tra có component Enemy không
            // Enemy e = enemy.GetComponent<Enemy>();
            // if (e != null)
            // {
            //     e.takeDamage(attackDamage);
            // }
            // Bat b = enemy.GetComponent<Bat>();
            // if (b != null)
            // {
            //     b.takeDamage(attackDamage);
            // }
            EnemyBase eb = enemy.GetComponent<EnemyBase>();
            if (eb != null)
            {
                eb.takeDamage(attackDamage);
                Debug.Log("Player hit enemy: " + enemy.name);
            }
        }
    }

    public void InputManager()
    {
        canReceiveInput = !canReceiveInput;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
