using UnityEngine;

public class PoolToAttack : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyObjects;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        foreach (var obj in enemyObjects)
        {
            if (obj != null)
            {
                Bat bat = obj.GetComponent<Bat>();
                if (bat != null)
                    bat.setAttack();    
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        foreach (var obj in enemyObjects)
        {
            if (obj != null)
            {
                Bat bat = obj.GetComponent<Bat>();
                if (bat != null)
                    bat.setAttack();      
            }
        }
    }
}
