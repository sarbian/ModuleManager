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

        /// <summary>Rust-coloured dust specks kicked up at the rear wheels; they stay where they fall and fade in about a second.</summary>
        internal static void AddDust(GameObject rover)
        {
            ParticleSystem dust = rover.AddComponent<ParticleSystem>();
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = dust.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0, 12 * Scale * worldPerPixel);
            main.startSize = 2 * Scale * worldPerPixel;
            main.startColor = (Color)DustColor;
            main.gravityModifier = 0;
            main.maxParticles = 200;

            ParticleSystem.EmissionModule emission = dust.emission;
            emission.rateOverTime = 25;

            // In the sprite's own units (100 px per unit, centre pivot): the rear wheel, at the ground
            ParticleSystem.ShapeModule shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.position = new Vector3((6 - Width / 2f) / 100f, (Height / 2f - 38) / 100f, 0);
            shape.scale = new Vector3(0.08f, 0.02f, 0);
            shape.randomDirectionAmount = 1;

            ParticleSystem.ColorOverLifetimeModule fade = dust.colorOverLifetime;
            fade.enabled = true;
            fade.color = new Gradient
            {
                alphaKeys = new[] { new GradientAlphaKey(0.9f, 0), new GradientAlphaKey(0, 1) },
                colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            };

            ParticleSystemRenderer renderer = rover.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended")) { mainTexture = DustTexture() };
            renderer.sortingOrder = 1;

            dust.Play();
        }

        private static readonly Color32 DustColor = new Color32(186, 120, 78, 255);

        private static Texture2D dustTexture;

        private static Texture2D DustTexture()
        {
            if (dustTexture != null)
                return dustTexture;
            dustTexture = new Texture2D(2, 2, TextureFormat.ARGB32, false) { filterMode = FilterMode.Point };
            Color32 white = Color.white;
            dustTexture.SetPixels32(new[] { white, white, white, white });
            dustTexture.Apply();
            return dustTexture;
        }

        private const int MarsSize = 48;

        private static Sprite marsSprite;

        /// <summary>A still Mars, at the same pixel scale as the rovers.</summary>
        private static GameObject MakeMars()
        {
            Init();
            if (marsSprite == null)
            {
                Texture2D tex = new Texture2D(MarsSize, MarsSize, TextureFormat.ARGB32, false);
                tex.LoadImage(Properties.Resources.mars);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.Apply();
                marsSprite = Sprite.Create(tex, new Rect(0, 0, MarsSize, MarsSize), new Vector2(0.5f, 0.5f));
                marsSprite.name = "mars";
            }

            GameObject mars = new GameObject("Mars");
            mars.AddComponent<SpriteRenderer>().sprite = marsSprite;
            mars.layer = LayerMask.NameToLayer("UI");
            mars.transform.localScale = marsSprite.pixelsPerUnit * Scale * worldPerPixel * Vector3.one;
            return mars;
        }

        /// <summary>-nrovers: the cat swarm around Mars, flown by rovers that leave dust.</summary>
        public static void LaunchRovers()
        {
            CatManager.LaunchSwarm(() =>
            {
                GameObject rover = MakeRover("Rover");
                AddDust(rover);
                return rover;
            }, MakeMars);
        }

        /// <summary>Opportunity day: one rover drives across the bottom of the screen, above MM's text.</summary>
        public static void LaunchCrossing()
        {
            GameObject rover = MakeRover("OpportunityRover");
            AddDust(rover);
            rover.AddComponent<RoverCrosser>();
        }
    }
}
