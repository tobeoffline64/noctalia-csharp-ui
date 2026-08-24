using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Noctalia.Core.Animation
{
    public enum NoctaliaEasing
    {
        Linear,
        EaseInQuad,
        EaseOutQuad,
        EaseInOutQuad,
        EaseOutCubic,
        EaseInOutCubic,
        EaseOutBack
    }

    public static class NoctaliaEasingFunctions
    {
        public static float Apply(NoctaliaEasing easing, float t)
        {
            t = Math.Clamp(t, 0.0f, 1.0f);

            switch (easing)
            {
                case NoctaliaEasing.Linear:
                    return t;

                case NoctaliaEasing.EaseInQuad:
                    return t * t;

                case NoctaliaEasing.EaseOutQuad:
                    return t * (2.0f - t);

                case NoctaliaEasing.EaseInOutQuad:
                    if (t < 0.5f) return 2.0f * t * t;
                    return -1.0f + (4.0f - 2.0f * t) * t;

                case NoctaliaEasing.EaseOutCubic:
                    {
                        float f = t - 1.0f;
                        return f * f * f + 1.0f;
                    }

                case NoctaliaEasing.EaseInOutCubic:
                    if (t < 0.5f) return 4.0f * t * t * t;
                    {
                        float f = 2.0f * t - 2.0f;
                        return 0.5f * f * f * f + 1.0f;
                    }

                case NoctaliaEasing.EaseOutBack:
                    {
                        const float c1 = 1.70158f;
                        const float c3 = c1 + 1.0f;
                        float f = t - 1.0f;
                        return 1.0f + c3 * f * f * f + c1 * f * f;
                    }
            }

            return t;
        }
    }

    /// <summary>
    /// Lightweight Noctalia animation engine supporting float, vector, and color lerping with easing curves.
    /// </summary>
    public class NoctaliaAnimationEngine
    {
        public static async Task AnimateAsync(
            float startVal,
            float endVal,
            int durationMs,
            NoctaliaEasing easing,
            Action<float> onStep,
            Action? onComplete = null)
        {
            if (durationMs <= 0)
            {
                onStep(endVal);
                onComplete?.Invoke();
                return;
            }

            int steps = Math.Max(1, durationMs / 16); // Target ~60 FPS (16ms per frame)
            int delayMs = durationMs / steps;

            for (int i = 1; i <= steps; i++)
            {
                float progress = i / (float)steps;
                float eased = NoctaliaEasingFunctions.Apply(easing, progress);
                float currentVal = startVal + (endVal - startVal) * eased;

                onStep(currentVal);
                await Task.Delay(delayMs);
            }

            onStep(endVal);
            onComplete?.Invoke();
        }
    }
}
