using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>Mid-level flag that updates the player's respawn point.</summary>
    public class Checkpoint : MonoBehaviour
    {
        public Transform spawnPoint;
        public Renderer flagRenderer;
        public Light glow;
        public Color activeColor = new Color(0.35f, 1f, 0.55f);

        bool activated;
        Vector3 flagBase;
        float pulse;

        void Start()
        {
            if (spawnPoint == null) spawnPoint = transform;
            if (flagRenderer != null) flagBase = flagRenderer.transform.localPosition;
        }

        void Update()
        {
            if (!activated) return;
            pulse += Time.deltaTime;
            if (flagRenderer != null)
            {
                var p = flagBase;
                p.y += Mathf.Sin(pulse * 2f) * 0.03f;
                flagRenderer.transform.localPosition = p;
            }
            if (glow != null) glow.intensity = 2.2f + Mathf.Sin(pulse * 3f) * 0.6f;
        }

        void OnTriggerEnter(Collider other)
        {
            if (activated) return;
            if (other.GetComponentInParent<PlayerController>() == null) return;
            Activate();
        }

        void Activate()
        {
            activated = true;
            var gm = GameManager.Instance;
            if (gm != null) gm.SetCheckpoint(spawnPoint.position + Vector3.up * 0.15f);

            if (flagRenderer != null)
            {
                var mpb = new MaterialPropertyBlock();
                flagRenderer.GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", activeColor);
                mpb.SetColor("_Color", activeColor);
                flagRenderer.SetPropertyBlock(mpb);
                flagRenderer.transform.localScale = new Vector3(1f, 1f, 1f);
            }
            if (glow != null) glow.color = activeColor;

            Effects.CreateBurst(spawnPoint.position + Vector3.up * 1.1f, activeColor, 26, 5f, 0.16f, 0.7f, 0.05f);
            AudioManager.EnsureInstance().PlaySfx("checkpoint");
            if (UIManager.Instance != null) UIManager.Instance.ShowToast("Checkpoint reached");
        }
    }
}
