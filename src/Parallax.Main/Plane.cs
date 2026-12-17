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
    }
}
