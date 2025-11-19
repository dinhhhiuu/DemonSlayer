using UnityEngine;
using System.Collections;

public abstract class EnemyBase : MonoBehaviour {
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Reference")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform player;

    [Header("Flip")]
    [SerializeField] private bool isFlipped = false;

    [Header("Death")]
    [SerializeField] private bool isDead = false;

    protected virtual void Start() {
        currentHealth = maxHealth;
    }

    // DAMAGE   
    public virtual void takeDamage(int damage) {
        currentHealth -= damage;

        if (animator != null) {
            animator.SetTrigger("Hurt");
        }

        if (currentHealth <= 0) {
            Die();
        }
    }

    // DEATH
    protected virtual void Die() {
        if (animator != null) {
            animator.SetBool("IsDead", true);
        }

        isDead = true;

        StartCoroutine(DestroyAfterSeconds(1.4f));
    }

    public bool IsDead() {
        return isDead;
    }

    IEnumerator DestroyAfterSeconds(float seconds) {
        yield return new WaitForSeconds(seconds);
        Destroy(gameObject);
    }

    // LOOK AT PLAYER
    public virtual void LookAtPlayer() {
        if (player == null) return;

        Vector3 flipped = transform.localScale;
        flipped.z *= -1f;

        if (transform.position.x > player.position.x && isFlipped) {
            transform.localScale = flipped;
            transform.Rotate(0f, 180f, 0f);
            isFlipped = false;
        } else if (transform.position.x < player.position.x && !isFlipped) {
            transform.localScale = flipped;
            transform.Rotate(0f, 180f, 0f);
            isFlipped = true;
        }
    }
}
