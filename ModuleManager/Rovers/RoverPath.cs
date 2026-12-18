namespace ModuleManager.Rovers
{
    public static class RoverPath
    {
        /// <summary>
        /// Left edge, in screen pixels, of a sprite crossing the screen left to right: fully off the left edge at the
        /// start of each crossing, fully off the right edge at its end, at constant speed, then again.
        /// </summary>
        public static float CrossingX(float elapsed, float screenWidth, float spriteWidth, float crossSeconds)
        {
            float t = elapsed % crossSeconds;
            if (t < 0)
                t += crossSeconds;
            return -spriteWidth + t / crossSeconds * (screenWidth + spriteWidth);
        }
    }
}
