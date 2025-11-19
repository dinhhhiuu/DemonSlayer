using UnityEngine;

public class PoolToAttack : MonoBehaviour {
    [SerializeField] private GameObject[] enemyObjects;

    private void Update() {
        if (enemyObjects.Length == 0) {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (!other.CompareTag("Player")) return;

        foreach (var obj in enemyObjects) {
            Bat bat = obj.GetComponent<Bat>();
            if (bat != null)
                bat.SetAttack(true);   
        }
    }

    private void OnTriggerExit2D(Collider2D other) {
        if (!other.CompareTag("Player")) return;

        foreach (var obj in enemyObjects) {
            Bat bat = obj.GetComponent<Bat>();
            if (bat != null)
                bat.SetAttack(false);  
        }
    }
}
