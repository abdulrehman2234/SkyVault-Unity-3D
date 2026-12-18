using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Hazard block / saw that ping-pongs along local offsets.</summary>
    public class MovingSaw : MonoBehaviour
    {
        public Vector3[] offsets = { Vector3.zero, new Vector3(3f, 0f, 0f) };
        public float speed = 1f;
        public Transform spinVisual;
        public float spinSpeed = 480f;

        Vector3 basePos;
        Vector3 origin;

        void Start()
        {
            basePos = transform.position;
        }

        void Update()
        {
            float duration = Mathf.Max(0.1f, speed);
            float t = Mathf.PingPong(Time.time / duration, 1f);
            int segments = Mathf.Max(1, offsets.Length - 1);
            float scaled = t * segments;
            int index = Mathf.Min(Mathf.FloorToInt(scaled), segments - 1);
            float f = scaled - index;
            Vector3 local = Vector3.Lerp(offsets[index], offsets[index + 1], f);
            transform.position = basePos + local;

            if (spinVisual != null)
                spinVisual.Rotate(Vector3.forward, spinSpeed * Time.deltaTime, Space.Self);
        }
    }
}
