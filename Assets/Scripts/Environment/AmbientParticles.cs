using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Spawns ambient particles around this transform (usually the camera).</summary>
    public class AmbientParticles : MonoBehaviour
    {
        public AmbientTheme theme = AmbientTheme.Dust;

        void Start()
        {
            Effects.CreateAmbient(transform, theme);
        }
    }
}
