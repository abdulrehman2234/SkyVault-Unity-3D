using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Timed spikes that pop out of the floor and retract.</summary>
    public class PopupSpike : MonoBehaviour
    {
        public Transform spikeGroup;
        public Collider hazardCollider;
        public float upTime = 0.9f;
        public float downTime = 1.5f;
        public float offset = 0f;
        public float upHeight = 1.1f;

        Vector3 basePos;
        float current;
        bool wasUp;
        float lastSfx;

        void Start()
        {
            if (spikeGroup == null) spikeGroup = transform;
            basePos = spikeGroup.localPosition;
            if (hazardCollider != null) hazardCollider.enabled = false;
        }

        void Update()
        {
            float cycle = Mathf.Max(0.4f, upTime + downTime);
            float t = Mathf.Repeat(Time.time + offset, cycle);
            float target = t < upTime ? 1f : 0f;
            current = Mathf.MoveTowards(current, target, Time.deltaTime * (target > current ? 8f : 3.5f));

            if (spikeGroup != null)
            {
                var p = basePos;
                p.y = basePos.y + current * upHeight;
                spikeGroup.localPosition = p;
            }
            if (hazardCollider != null)
                hazardCollider.enabled = current > 0.55f;

            if (current > 0.6f && !wasUp && Time.time - lastSfx > 0.5f)
            {
                lastSfx = Time.time;
                AudioManager.EnsureInstance().PlaySfx("spike", 0.6f);
            }
            wasUp = current > 0.6f;
        }
    }
}
