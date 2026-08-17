using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax.Main;

public sealed unsafe class GlfwWindow : IDisposable
{
    public Glfw Glfw { get; }
    public GL Gl { get; }
    public WindowHandle* Handle { get; }

    public GlfwWindow(int width, int height, string title)
    {
        Glfw = Glfw.GetApi();

        if (!Glfw.Init())
            throw new Exception("GLFW failed to initialize.");

        Glfw.WindowHint(WindowHintClientApi.ClientApi, ClientApi.OpenGL);
        Glfw.WindowHint(WindowHintInt.ContextVersionMajor, 3);
        Glfw.WindowHint(WindowHintInt.ContextVersionMinor, 3);
        Glfw.WindowHint(WindowHintOpenGlProfile.OpenGlProfile, OpenGlProfile.Core);
        Glfw.WindowHint(WindowHintBool.Resizable, true);

        Handle = Glfw.CreateWindow(width, height, title, null, null);
        if (Handle == null)
        {
            Glfw.Terminate();
            throw new Exception("GLFW failed to create a window");
        }

        Glfw.MakeContextCurrent(Handle);
        Glfw.SwapInterval(1);

        Gl = GL.GetApi(Glfw.GetProcAddress);

        Glfw.SetFramebufferSizeCallback(Handle, OnFramebufferResize);
    }

    private void OnFramebufferResize(WindowHandle* window, int width, int height)
    {
        Gl.Viewport(0, 0, (uint)width, (uint)height);
    }

    public bool ShouldClose => Glfw.WindowShouldClose(Handle);

    public void SwapBuffers() => Glfw.SwapBuffers(Handle);

    public void PollEvents() => Glfw.PollEvents();

    public void Dispose()
    {
        Glfw.DestroyWindow(Handle);
        Glfw.Terminate();
        Gl.Dispose();
        Glfw.Dispose();
    }
}