// --------------------------------------------------------------------------------
// Box.cs
// box
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Box : RenderObject
{
    public Box(float lx = 1.0f, float ly = 1.0f, float lz = 1.0f)
    {
        vertices = new[]
        {
                // +z face
                -lx/2, -ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,
                lx/2, -ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,
                lx/2,  ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,
                lx/2,  ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,
                -lx/2,  ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,
                -lx/2, -ly/2,  lz/2,  1f, 0f, 0f, 0.0f, 0.0f, 1.0f,

                // -z face
                lx/2, -ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,
                -lx/2, -ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,
                -lx/2,  ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,
                -lx/2,  ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,
                lx/2,  ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,
                lx/2, -ly/2, -lz/2,  0f, 1f, 0f, 0.0f, 0.0f, -1.0f,

                // +x face
                lx/2, -ly/2,  lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,
                lx/2, -ly/2, -lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,
                lx/2,  ly/2, -lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,
                lx/2,  ly/2, -lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,
                lx/2,  ly/2,  lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,
                lx/2, -ly/2,  lz/2,  0f, 0f, 1f, 1.0f, 0.0f, 0.0f,

                // -x face
                -lx/2, -ly/2, -lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,
                -lx/2, -ly/2,  lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,
                -lx/2,  ly/2,  lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,
                -lx/2,  ly/2,  lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,
                -lx/2,  ly/2, -lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,
                -lx/2, -ly/2, -lz/2,  1f, 1f, 0f, -1.0f, 0.0f, 0.0f,

                // +y face
                -lx/2,  ly/2,  lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,
                lx/2,  ly/2,  lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,
                lx/2,  ly/2, -lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,
                lx/2,  ly/2, -lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,
                -lx/2,  ly/2, -lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,
                -lx/2,  ly/2,  lz/2,  0f, 1f, 1f, 0.0f, 1.0f, 0.0f,

                // -y face
                -lx/2, -ly/2, -lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f,
                lx/2, -ly/2, -lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f,
                lx/2, -ly/2,  lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f,
                lx/2, -ly/2,  lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f,
                -lx/2, -ly/2,  lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f,
                -lx/2, -ly/2, -lz/2,  1f, 0f, 1f, 0.0f, -1.0f, 0.0f
        };
    }
}
