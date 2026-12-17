// --------------------------------------------------------------------------------
// Box.cs
// box
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Box : Object3D
{
    public Box(GL gl, float side = 0.5f)
    {
        float[] vertices =
        {
                -side, -side,  side,  1f, 0f, 0f,
                side, -side,  side,  1f, 0f, 0f,
                side,  side,  side,  1f, 0f, 0f,
                side,  side,  side,  1f, 0f, 0f,
                -side,  side,  side,  1f, 0f, 0f,
                -side, -side,  side,  1f, 0f, 0f,

                side, -side, -side,  0f, 1f, 0f,
                -side, -side, -side,  0f, 1f, 0f,
                -side,  side, -side,  0f, 1f, 0f,
                -side,  side, -side,  0f, 1f, 0f,
                side,  side, -side,  0f, 1f, 0f,
                side, -side, -side,  0f, 1f, 0f,

                side, -side,  side,  0f, 0f, 1f,
                side, -side, -side,  0f, 0f, 1f,
                side,  side, -side,  0f, 0f, 1f,
                side,  side, -side,  0f, 0f, 1f,
                side,  side,  side,  0f, 0f, 1f,
                side, -side,  side,  0f, 0f, 1f,

                -side, -side, -side,  1f, 1f, 0f,
                -side, -side,  side,  1f, 1f, 0f,
                -side,  side,  side,  1f, 1f, 0f,
                -side,  side,  side,  1f, 1f, 0f,
                -side,  side, -side,  1f, 1f, 0f,
                -side, -side, -side,  1f, 1f, 0f,

                -side,  side,  side,  0f, 1f, 1f,
                side,  side,  side,  0f, 1f, 1f,
                side,  side, -side,  0f, 1f, 1f,
                side,  side, -side,  0f, 1f, 1f,
                -side,  side, -side,  0f, 1f, 1f,
                -side,  side,  side,  0f, 1f, 1f,

                -side, -side, -side,  1f, 0f, 1f,
                side, -side, -side,  1f, 0f, 1f,
                side, -side,  side,  1f, 0f, 1f,
                side, -side,  side,  1f, 0f, 1f,
                -side, -side,  side,  1f, 0f, 1f,
                -side, -side, -side,  1f, 0f, 1f,
        };

        gl.GenVertexArrays(1, out vao);
        gl.BindVertexArray(vao);

        gl.GenBuffers(1, out vbo);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * vertices.Length), vertices, BufferUsageARB.StaticDraw);

        uint stride = 6 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);

        vertexAmount = (uint)(vertices.Length / 6);

        // ---------------------------------------------------- shaders

        uint vertexShader = gl.CreateShader(ShaderType.VertexShader);
        string vsource = File.ReadAllText("shaders/default.vs");
        gl.ShaderSource(vertexShader, vsource);
        gl.CompileShader(vertexShader);

        uint fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
        string fsource = File.ReadAllText("shaders/default.fs");
        gl.ShaderSource(fragmentShader, fsource);
        gl.CompileShader(fragmentShader);

        program = gl.CreateProgram();
        gl.AttachShader(program, vertexShader);
        gl.AttachShader(program, fragmentShader);
        gl.LinkProgram(program);

        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);

        projectionLoc = gl.GetUniformLocation(program, "uProjection");
        viewLoc = gl.GetUniformLocation(program, "uView");
        modelLoc = gl.GetUniformLocation(program, "uModel");
    }

    public override void Draw(GL gl, Mat4 projection, Mat4 view)
    {
        gl.UseProgram(program);

        gl.UniformMatrix4(projectionLoc, 1, false, projection.M);
        gl.UniformMatrix4(viewLoc, 1, false, view.M);

        fixed (float* ptr = model.M)
        {
            gl.UniformMatrix4(modelLoc, 1, false, ptr);
        }

        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Fill);
        gl.BindVertexArray(vao);
        gl.Enable(EnableCap.CullFace);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
    }
}
