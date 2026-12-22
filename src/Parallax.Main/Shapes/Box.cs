// --------------------------------------------------------------------------------
// Box.cs
// box
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Box : RenderObject
{
    public Box(GL gl, float lx = 1.0f, float ly = 1.0f, float lz = 1.0f) : base(gl)
    {
        float[] vertices =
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

        gl.GenVertexArrays(1, out vao);
        gl.BindVertexArray(vao);

        gl.GenBuffers(1, out vbo);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * vertices.Length), vertices, BufferUsageARB.StaticDraw);

        uint stride = 9 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.VertexAttribPointer(2, 3, GLEnum.Float, false, stride, (void*)(6 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);
        gl.EnableVertexAttribArray(2);

        vertexAmount = (uint)(vertices.Length / 9);
    }

    public override void Draw(GL gl, Mat4 projection, Mat4 view)
    {
        gl.UseProgram(program);
        SetRenderUniforms(gl, DefaultLocs, projection, view);

        gl.BindVertexArray(vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
    }
}
