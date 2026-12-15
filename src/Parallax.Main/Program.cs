//

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

internal unsafe class Program
{
    Glfw glfw;
    GL gl;

    static string vsource =
"""
#version 330 core
layout (location = 0) in vec2 aPos;

uniform mat4 uProjection;
uniform mat4 uModel;

void main()
{
    gl_Position = uProjection * uModel * vec4(aPos.x, aPos.y, 0.0, 1.0);
}
""";

static string fsource =
"""
#version 330 core
out vec4 FragColor;
void main()
{
    FragColor = vec4(0.4f, 0.2f, 0.1f, 1.0f);
}
""";

    public static void Main()
    {
        var program = new Program();
        program.Run();
    }

    public void Run()
    {
        glfw = Glfw.GetApi();
        glfw.Init();

        // set hints and create window
        glfw.WindowHint(WindowHintInt.ContextVersionMajor, 3);
        glfw.WindowHint(WindowHintInt.ContextVersionMinor, 3);
        glfw.WindowHint(WindowHintOpenGlProfile.OpenGlProfile, OpenGlProfile.Core);

        WindowHandle* window = glfw.CreateWindow(800, 600, "Parallax", null, null);
        glfw.MakeContextCurrent(window);
        glfw.SwapInterval(1);

        // load opengl function pointers
        gl = GL.GetApi(glfw.GetProcAddress);

        // callbacks
        glfw.SetFramebufferSizeCallback(window, OnFramebufferSize);

        // set initial viewport
        glfw.GetFramebufferSize(window, out int width, out int height);
        OnFramebufferSize(null, width, height);

        gl.ClearColor(0.0f, 0.0f, 0.2f, 1f);

        // setup
        float[] vertices = {-0.5f, -0.5f, 0.5f, -0.5f, 0.0f, 0.5f};

        uint vao;
        gl.GenVertexArrays(1, out vao);
        gl.BindVertexArray(vao);

        uint vbo;
        gl.GenBuffers(1, out vbo);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * vertices.Length), vertices, BufferUsageARB.StaticDraw);

        gl.VertexAttribPointer(0, 2, GLEnum.Float, false, 2 * sizeof(float), (void*)0);
        gl.EnableVertexAttribArray(0);

        uint vertexShader = gl.CreateShader(ShaderType.VertexShader);
        gl.ShaderSource(vertexShader, vsource);
        gl.CompileShader(vertexShader);

        uint fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
        gl.ShaderSource(fragmentShader, fsource);
        gl.CompileShader(fragmentShader);

        uint program = gl.CreateProgram();
        gl.AttachShader(program, vertexShader);
        gl.AttachShader(program, fragmentShader);
        gl.LinkProgram(program);

        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);

        // load uniforms
        int projectionLoc = gl.GetUniformLocation(program, "uProjection");
        int modelLoc = gl.GetUniformLocation(program, "uModel");

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();

            gl.Clear(ClearBufferMask.ColorBufferBit);

            gl.UseProgram(program);

            float t = (float)glfw.GetTime();
            Mat4 projection = Mat4.Perspective(MathF.PI / 3.0f, 800.0f / 600.0f, 0.1f, 100.0f);
            Mat4 model = Mat4.Translation(0, 0, -3) * Mat4.RotationY(t);

            // Mat4 projection = Mat4.Identity();
            // Mat4 model = Mat4.RotationZ(t);

            gl.UniformMatrix4(projectionLoc, 1, false, projection.M);
            gl.UniformMatrix4(modelLoc, 1, false, model.M);

            gl.BindVertexArray(vao);
            gl.DrawArrays(GLEnum.Triangles, 0, 3);

            glfw.SwapBuffers(window);
        }

        // cleanup
        glfw.DestroyWindow(window);
        glfw.Terminate();
        glfw.Dispose();
    }

    private void OnFramebufferSize(WindowHandle* window, int width, int height)
    {
        gl.Viewport(0, 0, (uint)width, (uint)height);
    }
}