using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Slow orbit used behind the menu and victory screens.</summary>
    public class MenuCameraOrbit : MonoBehaviour
    {
        public Vector3 pivot = new Vector3(0f, 2.5f, 8f);
        public float radius = 18f;
        public float height = 9f;
        public float degreesPerSecond = 3.2f;
        public float bob = 0.6f;
        public float fieldOfView = 52f;

        Camera cam;
        float angle;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam != null) cam.fieldOfView = fieldOfView;
            angle = 210f;
        }

        void LateUpdate()
        {
            angle += degreesPerSecond * Time.unscaledDeltaTime;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 pos = pivot + new Vector3(Mathf.Cos(rad) * radius, height + Mathf.Sin(Time.unscaledTime * 0.4f) * bob, Mathf.Sin(rad) * radius);
            transform.position = pos;
            transform.rotation = Quaternion.LookRotation((pivot + Vector3.up * 0.5f) - pos, Vector3.up);
        }
    }
}
