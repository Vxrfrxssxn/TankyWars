using UnityEngine;

namespace TankyWars
{
    /// <summary>
    /// Tank hull movement: forward/back drives along the hull's facing,
    /// left/right rotates (yaws) the hull. Physics-based so colliders and
    /// shells behave. Read input in Update, MOVE in FixedUpdate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TankController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 8f;   // metres per second
        [SerializeField] private float turnSpeed = 90f;  // degrees per second

        private Rigidbody rb;
        private float forwardInput;   // W/S or Up/Down   (-1..1)
        private float turnInput;      // A/D or Left/Right (-1..1)

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            // Keep the tank upright on the flat greybox.
            rb.constraints = RigidbodyConstraints.FreezeRotationX
                           | RigidbodyConstraints.FreezeRotationZ;
        }

        private void Update()
        {
            // Just cache input here — never move objects in Update.
            forwardInput = Input.GetAxis("Vertical");
            turnInput    = Input.GetAxis("Horizontal");
        }

        private void FixedUpdate()
        {
            // Move THROUGH the physics engine, not transform.position
            // (mixing transform writes with a Rigidbody = the classic jitter/tunnel bug).
            Vector3 step = transform.forward * forwardInput * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + step);

            float yaw = turnInput * turnSpeed * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, yaw, 0f));
        }
    }
}
