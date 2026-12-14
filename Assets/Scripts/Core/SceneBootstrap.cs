using UnityEngine;

namespace StylizedPlatformer
{
    /// <summary>
    /// Placed in every gameplay scene. Brings up the persistent managers and
    /// starts the level run once the scene's objects exist.
    /// </summary>
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] int levelNumber = 1;
        [SerializeField] string levelTitle = "";
        [SerializeField] Vector3 spawnPoint = Vector3.zero;

        void Start()
        {
            SettingsManager.EnsureInstance();
            AudioManager.EnsureInstance();
            var gm = GameManager.EnsureInstance();

            var player = FindFirstObjectByType<PlayerController>();
            Vector3 spawn = spawnPoint;
            if (player != null)
            {
                if (spawn == Vector3.zero) spawn = player.transform.position;
                player.Teleport(spawn, true);
                gm.BeginLevel(levelNumber, levelTitle, player, spawn);
            }
            else
            {
                gm.BeginLevel(levelNumber, levelTitle, null, spawn);
            }

            UIManager.EnsureInstance();
            AudioManager.EnsureInstance().PlayMusic();
        }
    }
}
