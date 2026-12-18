using System;
using UnityEngine;

namespace ModuleManager.Cats
{
    public static class CatManager
    {
        private static Sprite[] catFrames;
        private static Texture2D rainbow;
        private static int scale = 1;

        public static void LaunchCat()
        {
            InitCats();

            GameObject cat = LaunchCat(scale);
            cat.AddComponent<CatMover>();
        }

        public static void LaunchCats()
        {
            InitCats();
            LaunchSwarm(() => LaunchCat(scale));
        }

        /// <summary>
        /// A sun, 6 to 9 planets orbiting it, and 0 to 3 moons around each planet, all made by <paramref name="make"/>.
        /// With <paramref name="makeUprightSun"/>, the sun is made by it instead and doesn't turn as it moves.
        /// </summary>
        public static void LaunchSwarm(Func<GameObject> make, Func<GameObject> makeUprightSun = null)
        {
            Physics2D.gravity = Vector2.zero;

            GameObject catSun = (makeUprightSun ?? make)();
            CatOrbiter catSunOrbiter = catSun.AddComponent<CatOrbiter>();
            catSunOrbiter.Upright = makeUprightSun != null;
            catSunOrbiter.Init(null, 0);

            int cats = UnityEngine.Random.Range(6, 10);
            for (int i = 0; i < cats; i++)
            {
                GameObject cat = make();
                CatOrbiter catOrbiter = cat.AddComponent<CatOrbiter>();
                catOrbiter.Init(catSunOrbiter, Screen.height * 0.5f);

                int moons = UnityEngine.Random.Range(0, 4);

                for (int j = 0; j < moons; j++)
                {
                    GameObject catMoon = make();
                    CatOrbiter catMoonOrbiter = catMoon.AddComponent<CatOrbiter>();
                    catMoonOrbiter.Init(catOrbiter, Screen.height * 0.06f);
                }
            }
        }

        private static void InitCats()
        {
            Texture2D[] tex = new Texture2D[12];
            for (int i = 0; i < tex.Length; i++)
            {
                tex[i] = new Texture2D(70, 42, TextureFormat.ARGB32, false);
            }
            tex[0].LoadImage(Properties.Resources.cat1);
            tex[1].LoadImage(Properties.Resources.cat2);
            tex[2].LoadImage(Properties.Resources.cat3);
            tex[3].LoadImage(Properties.Resources.cat4);
            tex[4].LoadImage(Properties.Resources.cat5);
            tex[5].LoadImage(Properties.Resources.cat6);
            tex[6].LoadImage(Properties.Resources.cat7);
            tex[7].LoadImage(Properties.Resources.cat8);
            tex[8].LoadImage(Properties.Resources.cat9);
            tex[9].LoadImage(Properties.Resources.cat10);
            tex[10].LoadImage(Properties.Resources.cat11);
            tex[11].LoadImage(Properties.Resources.cat12);

            rainbow = new Texture2D(39, 36, TextureFormat.ARGB32, false);
            rainbow.LoadImage(Properties.Resources.rainbow);
            rainbow.Apply();

            catFrames = new Sprite[12];

            for (int i = 0; i < tex.Length; i++)
            {
                tex[i].Apply();
                catFrames[i] = Sprite.Create(tex[i], new Rect(0, 0, tex[i].width, tex[i].height), new Vector2(.5f, .5f));
                catFrames[i].name = "cat" + i;
            }

            scale = 1;
            if (Screen.height >= 1080)
                scale *= 2;
            if (Screen.height > 1440)
                scale *= 3;

            Physics2D.gravity = Vector2.zero;
        }

        private static GameObject LaunchCat(int scale)
        {
            GameObject cat = new GameObject("NyanCat");
            SpriteRenderer sr = cat.AddComponent<SpriteRenderer>();
            TrailRenderer trail = cat.AddComponent<TrailRenderer>();
            CatAnimator catAnimator = cat.AddComponent<CatAnimator>();

            sr.sprite = catFrames[0];

            trail.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended"));

            Debug.Log("material = " + trail.material);
            trail.material.mainTexture = rainbow;
            trail.time = TrailTime;
            trail.startWidth = 0.6f * scale * rainbow.height;
            ShapeTrail(trail);
            trail.Clear();
            cat.layer = LayerMask.NameToLayer("UI");

            catAnimator.frames = catFrames;

            cat.transform.localScale = 70 * scale * Vector3.one;
            AddSparkles(cat, 0.7f * scale);
            return cat;
        }

        /// <summary>How long a point of the rainbow stays, in seconds.</summary>
        internal const float TrailTime = 2;

        /// <summary>
        /// The rainbow keeps its full colour for the first 65 % of its length and is gone by 85 %;
        /// it keeps its full width for 75 %, then narrows to a rounded point, so its end never shows as a cut.
        /// Call it again after changing <see cref="TrailRenderer.startWidth"/>.
        /// </summary>
        internal static void ShapeTrail(TrailRenderer trail)
        {
            float width = trail.startWidth;
            trail.colorGradient = new Gradient
            {
                alphaKeys = new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.65f), new GradientAlphaKey(0, 0.85f), new GradientAlphaKey(0, 1) },
                colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            };
            trail.widthCurve = new AnimationCurve(new Keyframe(0, width), new Keyframe(0.75f, width), new Keyframe(1, width * 0.15f));
            trail.numCapVertices = 4;
            trail.numCornerVertices = 2;
        }

        /// <summary>
        /// Star sparkles shed from the back of the cat. They stay where they are shed and shine brightest
        /// late in their life, so the rainbow breaks up into stars where it fades out.
        /// <paramref name="pixel"/> is the world size of one of the cat sprite's pixels.
        /// </summary>
        private static void AddSparkles(GameObject cat, float pixel)
        {
            ParticleSystem sparkles = cat.AddComponent<ParticleSystem>();
            sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = sparkles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f * TrailTime, 1.1f * TrailTime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0, 6 * pixel);
            main.startSize = new ParticleSystem.MinMaxCurve(5 * pixel, 9 * pixel);
            main.startColor = new ParticleSystem.MinMaxGradient(SparkleColors()) { mode = ParticleSystemGradientMode.RandomColor };
            main.gravityModifier = 0;
            main.maxParticles = 100;

            ParticleSystem.EmissionModule emission = sparkles.emission;
            emission.rateOverTime = 14;

            // In the cat sprite's own units (100 px per unit, centre pivot): across the rainbow's height, behind the cat
            ParticleSystem.ShapeModule shape = sparkles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.position = new Vector3(-0.2f, 0, 0);
            shape.scale = new Vector3(0.1f, 0.3f, 0);
            shape.randomDirectionAmount = 1;

            ParticleSystem.SizeOverLifetimeModule size = sparkles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0.2f), new Keyframe(0.75f, 1), new Keyframe(1, 0)));

            ParticleSystem.ColorOverLifetimeModule fade = sparkles.colorOverLifetime;
            fade.enabled = true;
            fade.color = new Gradient
            {
                alphaKeys = new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.55f), new GradientAlphaKey(1, 0.85f), new GradientAlphaKey(0, 1) },
                colorKeys = new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            };

            ParticleSystemRenderer renderer = cat.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended")) { mainTexture = SparkleTexture() };
            renderer.sortingOrder = 3;

            sparkles.Play();
        }

        /// <summary>Two in five sparkles white, the rest one of the rainbow's colours.</summary>
        private static Gradient SparkleColors() => new Gradient
        {
            mode = GradientMode.Fixed,
            colorKeys = new[]
            {
                new GradientColorKey(Color.white, 0.4f),
                new GradientColorKey(new Color32(255, 70, 70, 255), 0.5f),
                new GradientColorKey(new Color32(255, 165, 40, 255), 0.6f),
                new GradientColorKey(new Color32(255, 240, 60, 255), 0.7f),
                new GradientColorKey(new Color32(80, 240, 60, 255), 0.8f),
                new GradientColorKey(new Color32(60, 170, 255, 255), 0.9f),
                new GradientColorKey(new Color32(130, 80, 255, 255), 1),
            },
            alphaKeys = new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) },
        };

        private static Texture2D sparkleTexture;

        /// <summary>A 7 x 7 pixel-art four-pointed star, white, for the particles to tint.</summary>
        private static Texture2D SparkleTexture()
        {
            if (sparkleTexture != null)
                return sparkleTexture;
            string[] rows =
            {
                "...#...",
                "...#...",
                "..###..",
                "#######",
                "..###..",
                "...#...",
                "...#...",
            };
            sparkleTexture = new Texture2D(7, 7, TextureFormat.ARGB32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            Color32[] pixels = new Color32[49];
            for (int y = 0; y < 7; y++)
                for (int x = 0; x < 7; x++)
                    pixels[y * 7 + x] = rows[y][x] == '#' ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            sparkleTexture.SetPixels32(pixels);
            sparkleTexture.Apply();
            return sparkleTexture;
        }
    }
}
