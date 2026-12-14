using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Finish portal. Completing the trigger wins the level.</summary>
    public class LevelGoal : MonoBehaviour
    {
        public Transform spinTarget;
        public float spinSpeed = 55f;
        float bobBase;
        float time;

        void Start()
        {
            if (spinTarget == null) spinTarget = transform;
            bobBase = spinTarget.localPosition.y;
        }

        void Update()
        {
            time += Time.deltaTime;
            if (spinTarget != null)
            {
                spinTarget.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.Self);
                var p = spinTarget.localPosition;
                p.y = bobBase + Mathf.Sin(time * 1.6f) * 0.15f;
                spinTarget.localPosition = p;
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerController>() == null) return;
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;
            Effects.CreateBurst(transform.position + Vector3.up * 1.2f, new Color(0.4f, 0.95f, 1f), 40, 8f, 0.2f, 0.9f, 0f);
            gm.CompleteLevel();
        }
    }
}
