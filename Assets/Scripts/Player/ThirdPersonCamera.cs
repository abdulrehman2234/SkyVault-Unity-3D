using UnityEngine;
using UnityEngine.InputSystem;

namespace StylizedPlatformer
{
    /// <summary>
    /// Smooth third-person orbit/follow camera with mouse look, sensitivity and
    /// invert settings, collision avoidance, sprint FOV kick and impact shake.
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public float pivotHeight = 1.5f;
        public float shoulderOffset = 0.4f;
        public float distance = 6.4f;
        public float minPitch = -18f;
        public float maxPitch = 72f;
        public float positionSmooth = 0.055f;
        public float pivotSmooth = 0.045f;
        public float mouseSensitivity = 0.16f;
        public float collisionRadius = 0.28f;
        public float minDistance = 1.1f;
        public float baseFov = 58f;
        public float sprintFov = 67f;
        public LayerMask collisionMask = ~0;

        PlayerController player;
        Camera cam;
        float yaw = 0f;
        float pitch = 17f;
        float currentDistance = 6.4f;
        float distanceVelocity;
        Vector3 pivot;
        Vector3 pivotVelocity;
        Vector3 shakeOffset;
        float shakeMagnitude;
        float shakeDuration;
        float shakeTimer;
        float fovVelocity;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = gameObject.AddComponent<Camera>();
            if (cam != null)
            {
                cam.fieldOfView = baseFov;
                cam.nearClipPlane = 0.08f;
            }
        }

        void Start()
        {
            AcquireTarget();
            if (target != null)
            {
                yaw = target.eulerAngles.y;
                pivot = target.position + Vector3.up * pivotHeight;
                Snap();
            }
        }

        void AcquireTarget()
        {
            if (target != null) return;
            var p = FindFirstObjectByType<PlayerController>();
            if (p != null)
            {
                target = p.transform;
                player = p;
                p.CameraRig = this;
            }
            else
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                if (go != null) target = go.transform;
            }
        }

        void LateUpdate()
        {
            AcquireTarget();
            if (target == null) return;

            bool paused = GameManager.Instance != null && GameManager.Instance.IsPaused;
            float dt = Time.deltaTime;

            if (!paused && Cursor.lockState == CursorLockMode.Locked && Mouse.current != null)
            {
                float sens = (SettingsManager.Instance != null ? SettingsManager.Instance.CameraSensitivity : 1f) * mouseSensitivity;
                Vector2 delta = Mouse.current.delta.ReadValue();
                yaw += delta.x * sens;
                float invert = SettingsManager.Instance != null && SettingsManager.Instance.InvertY ? -1f : 1f;
                pitch -= delta.y * sens * invert;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            Vector3 targetPivot = target.position + Vector3.up * pivotHeight;
            if (player != null)
            {
                float speed = player.CurrentSpeed;
                Vector3 lead = player.Velocity;
                lead.y = 0f;
                targetPivot += lead * 0.035f;
            }

            pivot = Vector3.SmoothDamp(pivot, targetPivot, ref pivotVelocity, pivotSmooth, Mathf.Infinity, dt);

            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 right = rot * Vector3.right;
            Vector3 back = rot * Vector3.back;
            Vector3 desiredOffset = back * distance + right * shoulderOffset;

            float targetDist = distance;
            if (Physics.SphereCast(pivot, collisionRadius, desiredOffset.normalized,
                out var hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                targetDist = Mathf.Max(minDistance, hit.distance - 0.12f);
            }
            currentDistance = Mathf.SmoothDamp(currentDistance, targetDist, ref distanceVelocity, 0.05f, Mathf.Infinity, dt);

            Vector3 desiredPos = pivot + desiredOffset.normalized * currentDistance;
            Vector3 smoothPos = Vector3.SmoothDamp(transform.position, desiredPos, ref positionVelocity, positionSmooth, Mathf.Infinity, dt);

            // keep the camera above ground level
            if (smoothPos.y < target.position.y - 0.6f) smoothPos.y = target.position.y - 0.6f;

            UpdateShake(dt);
            transform.position = smoothPos + shakeOffset;
            transform.rotation = Quaternion.LookRotation((pivot + shakeOffset * 0.3f) - transform.position, Vector3.up);

            if (cam != null)
            {
                float targetFov = player != null && player.IsSprinting ? sprintFov : baseFov;
                cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, targetFov, ref fovVelocity, 0.18f, Mathf.Infinity, dt);
            }
        }

        Vector3 positionVelocity;

        void UpdateShake(float dt)
        {
            if (shakeTimer > 0f)
            {
                shakeTimer -= dt;
                float falloff = shakeDuration > 0f ? Mathf.Clamp01(shakeTimer / shakeDuration) : 0f;
                shakeOffset = Random.insideUnitSphere * (shakeMagnitude * falloff);
            }
            else
            {
                shakeOffset = Vector3.Lerp(shakeOffset, Vector3.zero, 12f * dt);
            }
        }

        public void Shake(float magnitude, float duration)
        {
            if (magnitude < shakeMagnitude * (shakeTimer / Mathf.Max(0.01f, shakeDuration))) return;
            shakeMagnitude = magnitude;
            shakeDuration = duration;
            shakeTimer = duration;
        }

        public void Snap()
        {
            if (target == null) return;
            pivot = target.position + Vector3.up * pivotHeight;
            pivotVelocity = Vector3.zero;
            positionVelocity = Vector3.zero;
            currentDistance = distance;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.position = pivot + (rot * Vector3.back * distance);
            transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
        }

        public void SetYaw(float value) { yaw = value; }
    }
}
