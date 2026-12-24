using UnityEngine;

public class Sentinel : MonoBehaviour, IUnit
{
    private Vector2 direction;
    private bool jump;
    private Vector2 look;
    private Rigidbody rb;
    public float JumpPower;
    public float MoveSpeed;
    public float AirAccel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.transform.position = new Vector3(16, 10, 16);
        this.rb = gameObject.AddComponent<Rigidbody>();
        this.rb.constraints = RigidbodyConstraints.FreezeRotation;

        var col = GetComponent<Collider>();
        col.material.dynamicFriction = 0f;
        col.material.staticFriction = 0f;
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
    }

    void FixedUpdate()
    {
        bool grounded = IsGrounded();
        if (grounded) {
            if (this.jump) {
                this.rb.AddForce(Vector3.up * this.JumpPower, ForceMode.Impulse);
                this.jump = false;
            }
            
            Vector2 tVel = this.direction * this.MoveSpeed;

            float cxVel = Vector3.Dot(rb.linearVelocity, transform.right);
            float czVel = Vector3.Dot(rb.linearVelocity, transform.forward);

            float xVel = Mathf.MoveTowards(cxVel, tVel.x, 10 * Time.deltaTime);
            float zVel = Mathf.MoveTowards(czVel, tVel.y, 10 * Time.deltaTime);

            Vector3 xVec = transform.right * xVel;
            Vector3 zVec = transform.forward * zVel;
            Vector3 newVel = xVec + zVec;
            newVel.y = this.rb.linearVelocity.y;

            rb.linearVelocity = newVel;
        } else {
            Vector3 xVec = this.direction.x * transform.right * this.AirAccel * Time.deltaTime;
            Vector3 zVec = this.direction.y * transform.forward * this.AirAccel * Time.deltaTime;

            this.rb.linearVelocity += xVec + zVec;
        }
    }

    bool IsGrounded()
    {
        return Physics.CheckBox(transform.position - (new Vector3(0f, 0.88f, 0f)),
                new Vector3(.2f, .001f, .2f),
                this.transform.rotation,
                LayerMask.GetMask("Default"),
                QueryTriggerInteraction.Ignore);
    }
}
