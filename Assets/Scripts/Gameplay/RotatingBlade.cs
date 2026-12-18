using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Blade spinning around a configurable local axis.</summary>
    public class RotatingBlade : MonoBehaviour
    {
        public Vector3 localAxis = Vector3.up;
        public float degreesPerSecond = 210f;

        void Update()
        {
            transform.Rotate(localAxis, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
