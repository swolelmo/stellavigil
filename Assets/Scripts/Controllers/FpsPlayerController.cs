using UnityEngine;
using UnityEngine.InputSystem;

public class FpsPlayerController : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private IUnit unit;
    public float Sensitivity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.moveAction = InputSystem.actions.FindAction("Move");
        this.lookAction = InputSystem.actions.FindAction("Look");
        this.lookAction.performed += this.OnLook;
        this.jumpAction = InputSystem.actions.FindAction("Jump");
        this.unit = gameObject.GetComponent<IUnit>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        this.unit.Move(moveAction.ReadValue<Vector2>());
        if (this.jumpAction.IsPressed())
        {
            this.unit.Jump();
        }
    }

    void OnLook(InputAction.CallbackContext context)
    {
        this.unit.Look(context.ReadValue<Vector2>() * this.Sensitivity);
    }
}
