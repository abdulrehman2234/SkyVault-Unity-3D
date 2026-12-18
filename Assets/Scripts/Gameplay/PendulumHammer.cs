using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Sin-wave pendulum with a heavy hammer head hazard.</summary>
    public class PendulumHammer : MonoBehaviour
    {
        public float amplitude = 52f;
        public float period = 2.4f;
        public float phase = 0f;
        public Vector3 axis = Vector3.forward;

        void Update()
        {
            float angle = Mathf.Sin((Time.time / Mathf.Max(0.3f, period)) * Mathf.PI * 2f + phase) * amplitude;
            transform.localRotation = Quaternion.AngleAxis(angle, axis);
        }
    }
}
