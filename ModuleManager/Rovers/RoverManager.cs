using KSP.UI;
using ModuleManager.Cats;
using UnityEngine;

namespace ModuleManager.Rovers
{
    /// <summary>The Opportunity rover sprite on the loading screen.</summary>
    public static class RoverManager
    {
        internal const int Width = 46;
        internal const int Height = 40;
        private const float SecFrame = 0.12f;

        internal static Sprite[] Frames;

        /// <summary>Screen pixels per sprite pixel: 1, x2 at 1080p and up, x3 more above 1440p, as the cats.</summary>
        internal static int Scale = 1;

        private static float worldPerPixel = 1;

        private static void Init()
        {
            Scale = 1;
            if (Screen.height >= 1080)
                Scale *= 2;
            if (Screen.height > 1440)
                Scale *= 3;

            Camera camera = UIMainCamera.Camera;
            worldPerPixel = (camera.ScreenToWorldPoint(new Vector3(1, 0, -1)) - camera.ScreenToWorldPoint(new Vector3(0, 0, -1))).x;

            if (Frames != null)
                return;

            byte[][] data =
            {
                Properties.Resources.rover1, Properties.Resources.rover2,
                Properties.Resources.rover3, Properties.Resources.rover4,
            };
            Frames = new Sprite[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                Texture2D tex = new Texture2D(Width, Height, TextureFormat.ARGB32, false);
                tex.LoadImage(data[i]);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.Apply();
                Frames[i] = Sprite.Create(tex, new Rect(0, 0, Width, Height), new Vector2(0.5f, 0.5f));
                Frames[i].name = "rover" + i;
            }
        }

        /// <summary>A rover sprite with its drive animation, sized so one sprite pixel covers Scale screen pixels.</summary>
        internal static GameObject MakeRover(string name)
        {
            Init();

            GameObject rover = new GameObject(name);
            SpriteRenderer sr = rover.AddComponent<SpriteRenderer>();
            sr.sprite = Frames[0];
            CatAnimator animator = rover.AddComponent<CatAnimator>();
            animator.frames = Frames;
            animator.secFrame = SecFrame;
            rover.layer = LayerMask.NameToLayer("UI");
            rover.transform.localScale = Frames[0].pixelsPerUnit * Scale * worldPerPixel * Vector3.one;
            return rover;
        }

        /// <summary>Opportunity day: one rover drives across the bottom of the screen, above MM's text.</summary>
        public static void LaunchCrossing()
        {
            MakeRover("OpportunityRover").AddComponent<RoverCrosser>();
        }
    }
}
