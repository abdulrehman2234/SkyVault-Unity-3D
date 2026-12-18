using System.Collections;
using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Platform that shakes, drops, and respawns after the player lands on it.</summary>
    public class CrumblingPlatform : MonoBehaviour
    {
        public float shakeTime = 0.55f;
        public float fallTime = 1.1f;
        public float respawnDelay = 2.6f;
        public Transform visual;
        public Collider solidCollider;
        public Collider triggerZone;

        Vector3 visualStart;
        Quaternion visualRot;
        Vector3 colliderStart;
        bool triggered;
        bool cycling;

        void Start()
        {
            if (visual == null && transform.childCount > 0) visual = transform.GetChild(0);
            if (visual != null)
            {
                visualStart = visual.localPosition;
                visualRot = visual.localRotation;
            }
            if (solidCollider != null) colliderStart = solidCollider.transform.localPosition;
        }

        void OnTriggerEnter(Collider other)
        {
            if (triggered || cycling) return;
            if (other.GetComponentInParent<PlayerController>() == null) return;
            triggered = true;
            StartCoroutine(Cycle());
        }

        IEnumerator Cycle()
        {
            cycling = true;
            float t = 0f;
            while (t < shakeTime && visual != null)
            {
                t += Time.deltaTime;
                visual.localPosition = visualStart + Random.insideUnitSphere * 0.06f;
                yield return null;
            }
            if (visual != null) visual.localPosition = visualStart;

            if (solidCollider != null) solidCollider.enabled = false;
            if (triggerZone != null) triggerZone.enabled = false;
            AudioManager.EnsureInstance().PlaySfx("crumble", 0.8f);
            Effects.Dust(transform.position + Vector3.up * 0.1f, new Color(0.8f, 0.72f, 0.6f, 0.9f), 18, 2.2f);

            t = 0f;
            while (t < fallTime && visual != null)
            {
                t += Time.deltaTime;
                visual.localPosition = visualStart + Vector3.down * (t * t * 4f);
                visual.localRotation = visualRot * Quaternion.Euler(t * 60f, t * 35f, 0f);
                yield return null;
            }
            if (visual != null) visual.gameObject.SetActive(false);

            yield return new WaitForSeconds(respawnDelay);

            if (visual != null)
            {
                visual.gameObject.SetActive(true);
                visual.localPosition = visualStart;
                visual.localRotation = visualRot;
            }
            if (solidCollider != null) solidCollider.enabled = true;
            if (triggerZone != null) triggerZone.enabled = true;
            triggered = false;
            cycling = false;
        }
    }
}
