// --------------------------------------------------------------------------------
// AnimationUtils.cs
//
// --------------------------------------------------------------------------------

namespace Parallax;

internal static class AnimationUtils
{
    public static float InterpolateLinear(float x1, float y1, float x2, float y2, float xInput)
    {
        float slope = (y2 - y1) / (x2 - x1);
        float intersept = y1 - (slope*x1);
        return slope * xInput + intersept;
    }
}