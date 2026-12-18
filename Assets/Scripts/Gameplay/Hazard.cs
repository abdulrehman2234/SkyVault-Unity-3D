using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Generic damaging trigger. Attach to any hazard collider.</summary>
    public class Hazard : MonoBehaviour
    {
        public float hitCooldown = 0.6f;
        float nextHit;

        void OnTriggerEnter(Collider other) => TryHit(other);
        void OnTriggerStay(Collider other) => TryHit(other);
        void OnCollisionEnter(Collision collision) => TryHit(collision.collider);

        void TryHit(Collider other)
        {
            if (Time.time < nextHit) return;
            var player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;
            nextHit = Time.time + hitCooldown;
            player.TakeHit(transform.position);
        }
    }
}
