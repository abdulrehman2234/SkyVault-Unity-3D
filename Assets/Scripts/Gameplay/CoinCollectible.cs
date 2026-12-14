using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Animated collectible coin. Bonus coins are worth more and glow cyan.</summary>
    public class CoinCollectible : MonoBehaviour
    {
        public bool isBonus;
        public float spinSpeed = 150f;
        public float bobHeight = 0.18f;
        public float bobSpeed = 2.4f;

        Vector3 anchor;
        float phase;
        bool taken;

        public static int Collected { get; private set; }

        void Start()
        {
            anchor = transform.position;
            phase = Random.Range(0f, Mathf.PI * 2f);
        }

        void Update()
        {
            if (taken) return;
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            Vector3 p = anchor;
            p.y += Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
            transform.position = p;
        }

        void OnTriggerEnter(Collider other)
        {
            if (taken) return;
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            taken = true;
            Collected++;
            var gm = GameManager.Instance;
            if (gm != null) gm.AddCoin(isBonus);
            AudioManager.EnsureInstance().PlaySfx("coin", isBonus ? 1f : 0.85f);

            Color burstColor = isBonus ? new Color(0.35f, 0.95f, 1f) : new Color(1f, 0.82f, 0.2f);
            Effects.CreateBurst(transform.position, burstColor, isBonus ? 30 : 18, isBonus ? 6f : 4.5f, 0.14f, 0.55f, 0.1f);
            if (isBonus && CameraRigExists()) CameraRig().Shake(0.06f, 0.18f);
            if (UIManager.Instance != null) UIManager.Instance.CoinPop();
            Destroy(gameObject);
        }

        static bool CameraRigExists() => Object.FindFirstObjectByType<ThirdPersonCamera>() != null;
        static ThirdPersonCamera CameraRig() => Object.FindFirstObjectByType<ThirdPersonCamera>();
    }
}
