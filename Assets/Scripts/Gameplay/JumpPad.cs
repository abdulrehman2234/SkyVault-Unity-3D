using System.Collections;
using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Bounce pad that launches the player upward.</summary>
    public class JumpPad : MonoBehaviour
    {
        public float bounceForce = 18.5f;
        public Transform springVisual;
        public float cooldown = 0.25f;

        float readyAt;
        Vector3 baseScale;
        Coroutine squash;

        void Start()
        {
            if (springVisual != null) baseScale = springVisual.localScale;
        }

        void OnTriggerEnter(Collider other)
        {
            if (Time.time < readyAt) return;
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            readyAt = Time.time + cooldown;
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = new Vector3(rb.linearVelocity.x, bounceForce, rb.linearVelocity.z);
            player.KnockUp();

            AudioManager.EnsureInstance().PlaySfx("bounce");
            Effects.CreateBurst(transform.position + Vector3.up * 0.35f, new Color(0.75f, 0.95f, 1f), 24, 5f, 0.16f, 0.55f, 0.1f);
            if (player.CameraRig != null) player.CameraRig.Shake(0.04f, 0.15f);
            if (squash != null) StopCoroutine(squash);
            if (springVisual != null) squash = StartCoroutine(Squash());
        }

        IEnumerator Squash()
        {
            float t = 0f;
            while (t < 0.28f)
            {
                t += Time.deltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(t / 0.28f) * Mathf.PI);
                springVisual.localScale = new Vector3(baseScale.x * (1f + 0.15f * k), baseScale.y * (1f - 0.35f * k), baseScale.z * (1f + 0.15f * k));
                yield return null;
            }
            springVisual.localScale = baseScale;
        }
    }
}
