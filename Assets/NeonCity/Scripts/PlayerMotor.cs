using UnityEngine;

namespace NeonCity
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float walkSpeed = 3.8f;
        [SerializeField] float runSpeed = 6.2f;
        [SerializeField] float jumpHeight = 1.15f;
        [SerializeField] float gravity = -22f;
        [SerializeField] Transform cameraTransform;
        CharacterController controller;
        Vector3 verticalVelocity;
        Animator animator;

        public Transform CameraTransform { set => cameraTransform = value; }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            BuildVisiblePlaceholderIfNeeded();
            animator = GetComponentInChildren<Animator>();
        }

        void Update()
        {
            if (VehicleInteraction.IsPlayerDriving) return;
            Vector2 input = MobileControls.Move;
            float x = input.x + Input.GetAxisRaw("Horizontal");
            float y = input.y + Input.GetAxisRaw("Vertical");
            Vector2 moveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
            Transform cam = cameraTransform != null ? cameraTransform : Camera.main.transform;
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
            Vector3 move = forward * moveInput.y + right * moveInput.x;

            if (move.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 14f * Time.deltaTime);
            }

            bool running = Input.GetKey(KeyCode.LeftShift) || MobileControls.RunHeld;
            controller.Move(move * (running ? runSpeed : walkSpeed) * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (controller.isGrounded && (Input.GetKeyDown(KeyCode.Space) || MobileControls.ConsumeJump()))
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);

            if (animator != null)
            {
                animator.SetFloat("Speed", moveInput.magnitude * (running ? 1.6f : 1f));
                animator.SetBool("Grounded", controller.isGrounded);
            }
        }

        void BuildVisiblePlaceholderIfNeeded()
        {
            if (transform.childCount > 0) return;
            CreatePart(PrimitiveType.Capsule, "Body", new Vector3(0, 0.02f, 0), new Vector3(0.62f, 0.88f, 0.36f), new Color(0.08f, 0.16f, 0.25f));
            CreatePart(PrimitiveType.Sphere, "Head", new Vector3(0, 1.05f, 0), new Vector3(0.34f, 0.36f, 0.34f), new Color(0.72f, 0.48f, 0.32f));
            CreatePart(PrimitiveType.Capsule, "LeftArm", new Vector3(-0.43f, 0.12f, 0), new Vector3(0.2f, 0.62f, 0.2f), new Color(0.12f, 0.22f, 0.32f));
            CreatePart(PrimitiveType.Capsule, "RightArm", new Vector3(0.43f, 0.12f, 0), new Vector3(0.2f, 0.62f, 0.2f), new Color(0.12f, 0.22f, 0.32f));
            CreatePart(PrimitiveType.Capsule, "LeftLeg", new Vector3(-0.17f, -0.62f, 0), new Vector3(0.23f, 0.68f, 0.25f), new Color(0.12f, 0.12f, 0.16f));
            CreatePart(PrimitiveType.Capsule, "RightLeg", new Vector3(0.17f, -0.62f, 0), new Vector3(0.23f, 0.68f, 0.25f), new Color(0.12f, 0.12f, 0.16f));
        }

        void CreatePart(PrimitiveType type, string partName, Vector3 localPosition, Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            var renderer = part.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            renderer.material.color = color;
        }
    }
}