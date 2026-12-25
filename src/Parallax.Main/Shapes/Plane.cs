// --------------------------------------------------------------------------------
// Plane.cs
//
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Plane : RenderObject
{
    public Plane(float planeX = 1.0f, float planeY = 1.0f, float planeZ = 1.0f)
    {
        float px = planeX / 2;
        float py = planeY / 2;
        float pz = planeZ / 2;
        // position, color, normal
        vertices = new[]
        {
            -px, 0.0f, -pz,   1.0f, 1.0f, 1.0f,   0.0f, 1.0f, 0.0f,
            -px, 0.0f, pz,    0.0f, 1.0f, 1.0f,   0.0f, 1.0f, 0.0f,
             px, 0.0f, -pz,   0.0f, 0.0f, 1.0f,   0.0f, 1.0f, 0.0f,
            -px, 0.0f, pz,    0.0f, 0.0f, 1.0f,   0.0f, 1.0f, 0.0f,
             px, 0.0f, pz,    0.0f, 1.0f, 1.0f,   0.0f, 1.0f, 0.0f,
             px, 0.0f, -pz,   1.0f, 1.0f, 1.0f,   0.0f, 1.0f, 0.0f,
        };
    }
}
