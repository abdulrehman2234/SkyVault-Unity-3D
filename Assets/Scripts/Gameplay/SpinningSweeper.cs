using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Horizontal sweeper bar spinning around its root.</summary>
    public class SpinningSweeper : MonoBehaviour
    {
        public float degreesPerSecond = 85f;
        public float wobble = 0f;

        void Update()
        {
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.Self);
            if (wobble > 0f)
                transform.localRotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2f) * wobble * Time.deltaTime);
        }
    }
}
