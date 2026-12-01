using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] InputActionReference move;
    [SerializeField] PlayerBodyController bodyController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        move.action.Enable();
        move.action.performed += OnTiltActionPerformed;
    }

    private void Start()
    {

    }

    private void OnTiltActionPerformed(InputAction.CallbackContext c)
    {
        bodyController.Tilt(c.ReadValue<Vector2>().x);
    }
}
