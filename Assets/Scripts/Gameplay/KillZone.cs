using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Falls out of the world when the player touches it.</summary>
    public class KillZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player != null) player.FallOut();
        }
    }
}
