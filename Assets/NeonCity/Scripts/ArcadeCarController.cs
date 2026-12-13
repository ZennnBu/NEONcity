using UnityEngine;

namespace NeonCity
{
    [RequireComponent(typeof(Rigidbody))]
    public class ArcadeCarController : MonoBehaviour
    {
        [SerializeField] float acceleration = 16f;
        [SerializeField] float reversePower = 8f;
        [SerializeField] float turnSpeed = 75f;
        [SerializeField] float maxSpeed = 24f;
        Rigidbody body;
        public Rigidbody Body => body;
        public float SpeedKmh => body == null ? 0f : body.velocity.magnitude * 3.6f;

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 1100f;
            body.drag = 0.12f;
            body.angularDrag = 2.8f;
            body.centerOfMass = new Vector3(0, -0.45f, 0);
        }

        void FixedUpdate()
        {
            if (!VehicleInteraction.IsDriving(this)) return;
            float throttle = (Input.GetKey(KeyCode.W) || MobileControls.AccelerateHeld ? 1f : 0f)
                           - (Input.GetKey(KeyCode.S) || MobileControls.BrakeHeld ? 1f : 0f);
            float steer = Input.GetAxisRaw("Horizontal") + MobileControls.Steering;
            if (body.velocity.magnitude < maxSpeed || throttle < 0f)
                body.AddForce(transform.forward * (throttle >= 0 ? acceleration : reversePower) * throttle, ForceMode.Acceleration);
            float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 3f);
            if (body.velocity.sqrMagnitude > 0.3f)
                body.MoveRotation(body.rotation * Quaternion.Euler(0f, steer * turnSpeed * speedFactor * Time.fixedDeltaTime, 0f));
        }
    }
}