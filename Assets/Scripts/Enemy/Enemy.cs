using UnityEngine;

public class Enemy : EnemyBase {
    private void Update() {
        LookAtPlayer();
    }
}
