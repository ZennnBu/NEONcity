using UnityEngine;

namespace NeonCity
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(0f, 3.1f, -5.6f);
        [SerializeField] float followSmooth = 12f;
        [SerializeField] float lookHeight = 1.25f;
        [SerializeField] float minDistance = 1.1f;
        [SerializeField] float maxDistance = 7f;
        float yaw;
        float pitch = 12f;

        public Transform Target { get => target; set => target = value; }

        void LateUpdate()
        {
            if (target == null) return;
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(Input.touchCount - 1);
                if (touch.phase == TouchPhase.Moved && touch.position.x > Screen.width * 0.42f)
                {
                    yaw += touch.deltaPosition.x * 0.12f;
                    pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * 0.08f, -5f, 35f);
                }
            }
            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * 3f;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2f, -5f, 35f);
            }

            Quaternion rotation = Quaternion.Euler(pitch, yaw + target.eulerAngles.y, 0f);
            Vector3 desired = target.position + rotation * offset;
            Vector3 direction = desired - (target.position + Vector3.up * lookHeight);
            float distance = direction.magnitude;
            if (Physics.SphereCast(target.position + Vector3.up * lookHeight, 0.22f, direction.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
                desired = target.position + Vector3.up * lookHeight + direction.normalized * Mathf.Max(minDistance, hit.distance - 0.18f);

            transform.position = Vector3.Lerp(transform.position, desired, followSmooth * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * lookHeight);
        }
    }
}