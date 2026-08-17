using Silk.NET.OpenGL;

namespace Parallax.Main;

internal class Program
{
    public static void Main()
    {
        using var window = new GlfwWindow(1280, 720, "Parallax");
        var gl = window.Gl;

        while (!window.ShouldClose)
        {
            window.PollEvents();

            gl.ClearColor(0.08f, 0.09f, 0.11f, 1f);
            gl.Clear((uint)ClearBufferMask.ColorBufferBit);

            window.SwapBuffers();
        }
    }
}