using UnityEngine;
using UnityEngine.InputSystem;


public class CombatManager : MonoBehaviour
{
    public static CombatManager instance;

    public bool canReceiveInput;
    public bool inputReceived;
    
    private void Awake() {
        instance = this;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed) {
            if (canReceiveInput) {
                inputReceived = true;
                canReceiveInput = false;
            } else {
                return;
            }
        }
    }

    public void InputManager() {
        if (!canReceiveInput) {
            canReceiveInput = true;
        } else {
            canReceiveInput = false;
        }
    }
}
