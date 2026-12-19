using UnityEngine;

namespace ScrollOfDoom
{
    /// Starts the game in whatever scene is open: put this component in a scene (Assets/ScrollOfDoom/Scenes/Main.unity
    /// has one), or just press Play: if no scene has it, it creates itself after the first scene loads.
    public class Bootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            if (FindFirstObjectByType<Bootstrap>() || FindFirstObjectByType<Game>()) return;
            new GameObject("Scroll of Doom Bootstrap").AddComponent<Bootstrap>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            EnsureCamera();
            if (!FindFirstObjectByType<Game>()) CreateGame(transform);
        }

        public static Game CreateGame(Transform parent)
        {
            var go = new GameObject("Scroll of Doom");
            if (parent) go.transform.SetParent(parent, false);
            return go.AddComponent<Game>();
        }

        static void EnsureCamera()
        {
            // the UI is a screen-space overlay canvas; the camera only clears the background and hosts the AudioListener
            var cam = Camera.main;
            if (!cam)
            {
                cam = new GameObject("Main Camera").AddComponent<Camera>();
                cam.tag = "MainCamera";
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UIKit.Bg;
            cam.orthographic = true;
            if (!FindFirstObjectByType<AudioListener>()) cam.gameObject.AddComponent<AudioListener>();
        }
    }
}
