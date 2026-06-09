using UnityEngine;

public class TankController : MonoBehaviour
      {
          [Header("Movement")]
          [Tooltip("Drive speed forward/back (metres per second).")]
          [SerializeField] private float moveSpeed = 8f;

          [Tooltip("Turn speed left/right (degrees per second).")]
          [SerializeField] private float turnSpeed = 90f;

          private Rigidbody rb;     // the physics body we move (cached once)
          private float driveInput; // -1..1 from W/S
          private float turnInput;  // -1..1 from A/D

          private void Awake()
          {
              // RequireComponent guarantees a Rigidbody exists on this object.
              rb = GetComponent<Rigidbody>();
          }

          private void Update()
          {
              // Read input every frame (Update) for responsiveness.
              driveInput = Input.GetAxis("Vertical");   // W/S or Up/Down
              turnInput  = Input.GetAxis("Horizontal"); // A/D or Left/Right
          }

          private void FixedUpdate()
          {
              // Apply movement in FixedUpdate, in step with the physics engine.
              // Writing to transform directly would fight physics and cause jitter.
              Move();
              Turn();
          }

          private void Move()
          {
              // Drive along the tank's own forward direction.
              Vector3 movement = transform.forward * driveInput * moveSpeed * Time.fixedDeltaTime;
              rb.MovePosition(rb.position + movement);
          }

          private void Turn()
          {
              // Rotate around the up (Y) axis. Multiplying quaternions combines rotations.
              float turnDegrees = turnInput * turnSpeed * Time.fixedDeltaTime;
              Quaternion turnRotation = Quaternion.Euler(0f, turnDegrees, 0f);
              rb.MoveRotation(rb.rotation * turnRotation);
          }
      }
  