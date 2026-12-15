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

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();

            gl.Clear(ClearBufferMask.ColorBufferBit);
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