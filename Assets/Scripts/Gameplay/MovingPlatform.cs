using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Kinematic platform that travels between offsets and carries the player.</summary>
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3[] offsets = { Vector3.zero, new Vector3(4f, 0f, 0f) };
        public float travelTime = 3.2f;
        public float phase = 0f;
        public bool carryPlayer = true;

        Rigidbody rb;
        Transform passenger;
        Vector3 basePosition;
        bool running;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        void Start()
        {
            basePosition = transform.position;
            running = true;
        }

        void FixedUpdate()
        {
            if (!running || offsets == null || offsets.Length < 2) return;
            float duration = Mathf.Max(0.5f, travelTime);
            float t = Mathf.PingPong(Time.time / duration + phase, 1f);
            Vector3 local = Evaluate(t);
            Vector3 target = basePosition + local;
            rb.MovePosition(target);
        }

        Vector3 Evaluate(float t)
        {
            int segments = offsets.Length - 1;
            float scaled = Mathf.Clamp01(t) * segments;
            int index = Mathf.Min(Mathf.FloorToInt(scaled), segments - 1);
            float f = scaled - index;
            return Vector3.Lerp(offsets[index], offsets[index + 1], f);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!carryPlayer) return;
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;
            passenger = player.transform;
            player.transform.SetParent(transform, true);
        }

        void OnTriggerExit(Collider other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;
            if (player.transform.parent == transform)
                player.transform.SetParent(null, true);
            if (passenger == player.transform) passenger = null;
        }

        void OnDisable()
        {
            if (passenger != null && passenger.parent == transform)
                passenger.SetParent(null, true);
            passenger = null;
        }
    }
}
