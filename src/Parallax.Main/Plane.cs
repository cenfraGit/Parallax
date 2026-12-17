// --------------------------------------------------------------------------------
// Plane.cs
//
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Plane : Object3D
{
    public Plane(GL gl, float planeX = 1.0f, float planeY = 1.0f, float planeZ = 1.0f)
    {
        float px = planeX / 2;
        float py = planeY / 2;
        float pz = planeZ / 2;
        float[] vertices =
        {
            -px, 0.0f, -pz, 1.0f, 1.0f, 1.0f,
            -px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, -pz, 1.0f, 1.0f, 1.0f,
            -px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, -pz, 1.0f, 1.0f, 1.0f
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

        // gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Fill);
        // gl.BindVertexArray(vao);
        // gl.Enable(EnableCap.CullFace);
        // gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
        // gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
        // gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);

        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
        gl.BindVertexArray(vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
    }
}
