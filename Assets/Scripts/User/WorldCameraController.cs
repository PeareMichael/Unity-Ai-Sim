using UnityEngine;
using UnityAiSim.World;

namespace UnityAiSim.User
{
    /// <summary>Free-flying user camera. The user has no avatar or character controller in this first prototype.</summary>
    public sealed class WorldCameraController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float fastMultiplier = 3f;
        [SerializeField] private float lookSensitivity = 2f;
        [Header("Interaction")]
        [SerializeField] private float reach = 4f;
        [SerializeField] private float holdDistance = 2.5f;
        [SerializeField] private float throwImpulse = 7f;
        [SerializeField] private LayerMask interactionMask = ~0;

        private Rigidbody heldBody;
        private float pitch;
        private MobileTouchControls mobile;

        private void Start()
        {
            mobile = GetComponent<MobileTouchControls>();
            if (Application.isMobilePlatform) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else LockCursor();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
            if (!Application.isMobilePlatform && Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) LockCursor();
            if (Application.isMobilePlatform)
            {
                Vector2 touchLook = mobile != null ? mobile.ConsumeLookDelta() : Vector2.zero;
                Look(touchLook.x, touchLook.y, 1f);
            }
            else if (Cursor.lockState == CursorLockMode.Locked) Look(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"), lookSensitivity);

            Move();
            bool touchGrab = mobile != null && mobile.ConsumeGrab();
            bool touchThrow = mobile != null && mobile.ConsumeThrow();
            bool touchNudge = mobile != null && mobile.ConsumeNudge();
            if (Input.GetKeyDown(KeyCode.E) || touchGrab) TogglePickup();
            if (Input.GetKeyDown(KeyCode.Q) || touchThrow) ThrowHeld();
            if ((Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked || touchNudge) && heldBody == null) Nudge();
        }

        private void Look(float yawInput, float pitchInput, float sensitivity)
        {
            float yaw = yawInput * sensitivity;
            pitch = Mathf.Clamp(pitch - pitchInput * sensitivity, -85f, 85f);
            transform.rotation = Quaternion.Euler(pitch, transform.eulerAngles.y + yaw, 0f);
        }

        private void Move()
        {
            float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? fastMultiplier : 1f);
            Vector2 mobileMove = mobile != null ? mobile.MoveVector : Vector2.zero;
            Vector3 planar = transform.forward * (Input.GetAxisRaw("Vertical") + mobileMove.y)
                           + transform.right * (Input.GetAxisRaw("Horizontal") + mobileMove.x);
            float mobileVertical = mobile != null ? mobile.VerticalInput : 0f;
            Vector3 vertical = Vector3.up * ((Input.GetKey(KeyCode.Space) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftControl) ? 1f : 0f) + mobileVertical);
            transform.position += Vector3.ClampMagnitude(planar + vertical, 1f) * speed * Time.unscaledDeltaTime;
        }

        private void TogglePickup()
        {
            if (heldBody != null) { ReleaseHeld(); return; }
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach, interactionMask))
            {
                Rigidbody body = hit.rigidbody;
                if (body != null && !body.isKinematic)
                {
                    heldBody = body;
                    heldBody.useGravity = false;
                    heldBody.velocity = Vector3.zero;
                    heldBody.angularVelocity = Vector3.zero;
                }
            }
        }

        private void FixedUpdate()
        {
            if (heldBody == null) return;
            Vector3 target = transform.position + transform.forward * holdDistance;
            heldBody.MovePosition(Vector3.Lerp(heldBody.position, target, 0.35f));
            heldBody.MoveRotation(Quaternion.Slerp(heldBody.rotation, Quaternion.identity, 0.08f));
        }

        private void ReleaseHeld()
        {
            if (heldBody == null) return;
            heldBody.useGravity = true;
            heldBody = null;
        }

        private void ThrowHeld()
        {
            if (heldBody == null) return;
            Rigidbody body = heldBody;
            ReleaseHeld();
            body.AddForce(transform.forward * throwImpulse, ForceMode.VelocityChange);
        }

        private void Nudge()
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach, interactionMask) && hit.rigidbody != null)
                hit.rigidbody.AddForceAtPosition(transform.forward * 3f, hit.point, ForceMode.Impulse);
        }

        private void LockCursor() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }

        private void OnGUI()
        {
            if (Application.isMobilePlatform) return;
            GUI.Label(new Rect(16, 14, 500, 24), "WASD move | Space/Ctrl up/down | Shift faster | E grab/drop | Q throw | Click nudge | Esc unlock");
            GUI.Label(new Rect(Screen.width / 2f - 4f, Screen.height / 2f - 10f, 20f, 20f), "+");
        }

        private void OnDisable()
        {
            if (heldBody != null) ReleaseHeld();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
