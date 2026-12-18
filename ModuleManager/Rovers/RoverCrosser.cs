using System.Diagnostics.CodeAnalysis;
using KSP.UI;
using UnityEngine;

namespace ModuleManager.Rovers
{
    /// <summary>Drives the rover left to right across the screen, its wheels just above MM's text.</summary>
    public class RoverCrosser : MonoBehaviour
    {
        private const float CrossSeconds = 20;
        private const int GapAboveText = 6;

        private float start;

        [SuppressMessage("CodeQuality", "IDE0051", Justification = "Called by Unity")]
        private void Start()
        {
            start = Time.realtimeSinceStartup;
        }

        [SuppressMessage("CodeQuality", "IDE0051", Justification = "Called by Unity")]
        private void Update()
        {
            if (UIMainCamera.Camera == null)
                return;
            int scale = RoverManager.Scale;
            float width = RoverManager.Width * scale;
            float height = RoverManager.Height * scale;
            float left = RoverPath.CrossingX(Time.realtimeSinceStartup - start, Screen.width, width, CrossSeconds);
            float bottom = ModuleManager.TextTopScreenY + GapAboveText * scale;
            transform.position = UIMainCamera.Camera.ScreenToWorldPoint(new Vector3(left + width / 2, bottom + height / 2, -1));
        }
    }
}
