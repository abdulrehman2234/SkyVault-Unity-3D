using UnityEngine;

namespace StylizedPlatformer
{
    public enum AmbientTheme { Dust, Leaves, Snow, Embers, Stars }

    /// <summary>
    /// Runtime particle/VFX factory. Keeps effects self-contained (no prefab
    /// references) so they work in every level and in builds.
    /// </summary>
    public static class Effects
    {
        static Material particleMat;
        static Material ParticleMaterial
        {
            get
            {
                if (particleMat != null) return particleMat;
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                particleMat = new Material(shader) { name = "FX Particle" };
                if (particleMat.HasProperty("_BaseColor")) particleMat.SetColor("_BaseColor", Color.white);
                if (particleMat.HasProperty("_Color")) particleMat.SetColor("_Color", Color.white);
                return particleMat;
            }
        }

        public static ParticleSystem CreateBurst(Vector3 position, Color color, int count = 20,
            float speed = 5f, float size = 0.16f, float lifetime = 0.65f, float gravity = 0.15f)
        {
            var go = new GameObject("FX Burst");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startColor = color;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = Mathf.Max(32, count * 2);
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            var sizeOver = ps.sizeOverLifetime;
            sizeOver.enabled = true;
            sizeOver.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));

            var colorOver = ps.colorOverLifetime;
            colorOver.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOver.color = grad;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = ParticleMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            ps.Play();
            Object.Destroy(go, lifetime + 0.6f);
            return ps;
        }

        public static ParticleSystem Dust(Vector3 position, Color color, int count = 12, float speed = 1.6f)
        {
            var go = new GameObject("FX Dust");
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 0.2f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.3f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
            main.startColor = color;
            main.gravityModifier = -0.06f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.35f;

            var sizeOver = ps.sizeOverLifetime;
            sizeOver.enabled = true;
            sizeOver.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.2f));

            var colorOver = ps.colorOverLifetime;
            colorOver.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.7f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOver.color = grad;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = ParticleMaterial;

            ps.Play();
            Object.Destroy(go, 1.3f);
            return ps;
        }

        public static TrailRenderer CreateTrail(Transform parent, Color color)
        {
            var go = new GameObject("Sprint Trail");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            var trail = go.AddComponent<TrailRenderer>();
            trail.time = 0.38f;
            trail.startWidth = 0.38f;
            trail.endWidth = 0.02f;
            trail.minVertexDistance = 0.08f;
            trail.material = Shader.Find("Universal Render Pipeline/Particles/Unlit") != null
                ? new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"))
                : new Material(Shader.Find("Sprites/Default"));
            trail.material.SetColor("_BaseColor", color);
            trail.material.SetColor("_Color", color);
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color * 0.6f, 1f) },
                new[] { new GradientAlphaKey(0.55f, 0f), new GradientAlphaKey(0f, 1f) });
            trail.colorGradient = grad;
            trail.emitting = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;
            return trail;
        }

        public static ParticleSystem CreateAmbient(Transform follow, AmbientTheme theme)
        {
            var go = new GameObject("Ambient Particles");
            go.transform.SetParent(follow, false);
            var ps = go.AddComponent<ParticleSystem>();

            Color color;
            float rate, speed, size, lifetime, gravity;
            switch (theme)
            {
                case AmbientTheme.Snow:
                    color = new Color(0.92f, 0.97f, 1f, 0.9f);
                    rate = 24f; speed = 0.7f; size = 0.10f; lifetime = 9f; gravity = 0.02f;
                    break;
                case AmbientTheme.Embers:
                    color = new Color(1f, 0.62f, 0.25f, 0.85f);
                    rate = 10f; speed = 0.5f; size = 0.07f; lifetime = 7f; gravity = -0.015f;
                    break;
                case AmbientTheme.Leaves:
                    color = new Color(0.82f, 0.9f, 0.42f, 0.9f);
                    rate = 9f; speed = 1.1f; size = 0.12f; lifetime = 8f; gravity = 0.015f;
                    break;
                case AmbientTheme.Stars:
                    color = new Color(0.8f, 0.9f, 1f, 0.8f);
                    rate = 7f; speed = 0.25f; size = 0.08f; lifetime = 10f; gravity = 0f;
                    break;
                default:
                    color = new Color(1f, 0.96f, 0.8f, 0.55f);
                    rate = 12f; speed = 0.35f; size = 0.06f; lifetime = 10f; gravity = 0f;
                    break;
            }

            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.maxParticles = 500;

            var emission = ps.emission;
            emission.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(46f, 26f, 46f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.45f;
            noise.frequency = 0.25f;
            noise.scrollSpeed = 0.35f;

            var colorOver = ps.colorOverLifetime;
            colorOver.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
            colorOver.color = grad;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = ParticleMaterial;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            ps.Play();
            return ps;
        }
    }
}
