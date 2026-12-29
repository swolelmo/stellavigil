using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Sentinel : MonoBehaviour, IUnit
{
    private Vector2 direction;
    private bool jump;
    private bool grounded;
    private Vector2 look;
    private CharacterController controller;
    private Vector3 velocity;
    public float JumpHeight;
    public float MoveSpeed;
    public float Gravity;
    public float AirAccel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(1, 10, 1);
        controller = GetComponent<CharacterController>();
        velocity = new Vector3(0, -2f, 0);
        grounded = false;

        var col = GetComponent<Collider>();
    }

    public void Move(Vector2 direction)
    {
        this.direction = direction;
    }

    public void Jump()
    {
        this.jump = true;
    }

    public void Look(Vector2 direction)
    {
        this.look += direction;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * this.look.x);

        this.look = Vector2.zero;

        grounded = controller.isGrounded;
        if (grounded)
        {
            // Slight downward velocity to keep grounded stable
            if (velocity.y < -2f)
                velocity.y = -2f;
        }

        // Jump using WasPressedThisFrame()
        if (grounded && jump)
        {
            velocity.y = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }

        jump = false;

        // Apply gravity
        velocity.y += Gravity * Time.deltaTime;

        // Move
        Vector3 forwardMove = direction.y * MoveSpeed * transform.forward;
        Vector3 strafeMove = direction.x * MoveSpeed * transform.right;
        Vector3 finalMove = forwardMove + strafeMove;
        if (grounded) {
            velocity.x = finalMove.x;
            velocity.z = finalMove.z;
        } else {
            velocity += transform.right * direction.x * 2f * MoveSpeed * Time.deltaTime;
            velocity += transform.forward * direction.y * 2f * MoveSpeed * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }
}
