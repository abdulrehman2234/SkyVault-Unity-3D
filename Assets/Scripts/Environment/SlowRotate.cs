using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Very slow decorative rotation for floating background props.</summary>
    public class SlowRotate : MonoBehaviour
    {
        public Vector3 degreesPerSecond = new Vector3(0f, 2f, 0f);
        public float bobAmplitude = 0.4f;
        public float bobSpeed = 0.25f;

        Vector3 start;

        void Start() => start = transform.localPosition;

        void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
            if (bobAmplitude > 0f)
            {
                var p = start;
                p.y += Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
                transform.localPosition = p;
            }
        }
    }
}
