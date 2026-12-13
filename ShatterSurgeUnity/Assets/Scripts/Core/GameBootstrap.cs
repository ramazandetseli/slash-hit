using UnityEngine;

namespace ShatterSurge
{
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            MaterialFactory.ClearCache();

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            else if (cam.GetComponent<AudioListener>() == null)
            {
                cam.gameObject.AddComponent<AudioListener>();
            }

            cam.clearFlags = CameraClearFlags.SolidColor;

            Light dirLight = Object.FindObjectOfType<Light>();
            if (dirLight == null)
            {
                GameObject lightObj = new GameObject("Directional Light");
                dirLight = lightObj.AddComponent<Light>();
                dirLight.type = LightType.Directional;
                dirLight.intensity = 1.15f;
                dirLight.color = new Color(0.95f, 0.98f, 1.0f, 1f);
                lightObj.transform.rotation = Quaternion.Euler(32f, -22f, 0f);
            }

            CameraRig cameraRig = cam.GetComponent<CameraRig>();
            if (cameraRig == null) cameraRig = cam.gameObject.AddComponent<CameraRig>();
            cameraRig.Initialize(cam);

            ProceduralAudio audio = GetOrAddChild<ProceduralAudio>("ProceduralAudio");
            audio.Initialize();

            CorridorGenerator corridor = GetOrAddChild<CorridorGenerator>("CorridorGenerator");
            corridor.Initialize();

            BossController boss = GetOrAddChild<BossController>("BossController");
            boss.Initialize(corridor, audio);

            InputHandler input = GetOrAddChild<InputHandler>("InputHandler");
            input.Initialize(cam);

            LeaderboardService leaderboard = GetOrAddChild<LeaderboardService>("LeaderboardService");
            leaderboard.Initialize();

            MultiplayerManager multiplayer = GetOrAddChild<MultiplayerManager>("MultiplayerManager");

            UIManager ui = GetOrAddChild<UIManager>("UIManager");
            GameManager game = GetOrAddChild<GameManager>("GameManager");
            AdManager ads = GetOrAddChild<AdManager>("AdManager");

            ui.Initialize(game, audio, leaderboard, multiplayer);
            ads.Initialize(ui, audio);
            game.Initialize(corridor, cameraRig, input, audio, ads, ui, boss, leaderboard, multiplayer);
        }

        private T GetOrAddChild<T>(string childName) where T : Component
        {
            T existing = GetComponentInChildren<T>();
            if (existing != null) return existing;

            Transform existingChild = transform.Find(childName);
            GameObject target = existingChild != null ? existingChild.gameObject : new GameObject(childName);
            target.transform.SetParent(transform, false);
            return target.AddComponent<T>();
        }
    }
}
