using UnityEngine;

public class Bat : EnemyBase {
    private bool isAttack = false;

    private void Update() {
        LookAtPlayer();
    }

    public void SetAttack(bool isAttack) {
        this.isAttack = isAttack;
    }

    public bool GetAttack() {
        return isAttack;
    }
}
