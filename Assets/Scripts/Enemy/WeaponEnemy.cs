using UnityEngine;

public class WeaponEnemy : MonoBehaviour
{
    public int attackDamage = 20;
    
    public Vector3 attackOffset;
    public float attackRange = 1f;
    public LayerMask attackMask;

    public void Attack() {
        Vector3 pos = transform.position;
        pos += transform.right * attackOffset.x;
        pos += transform.up * attackOffset.y;

        Collider2D colInfo = Physics2D.OverlapCircle(pos, attackRange, attackMask);
        if (colInfo != null) {
            PlayerController player = colInfo.GetComponent<PlayerController>();
            if (player != null)
            {
                player.takeDamage(attackDamage); 
                Debug.Log("Enemy hit player: " + colInfo.name);
            }
        }
    }

    // Draw attack range
    private void OnDrawGizmosSelected() {
        Vector3 pos = transform.position;
        pos += transform.right * attackOffset.x;
        pos += transform.up * attackOffset.y;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pos, attackRange);
    }
}
