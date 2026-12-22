// --------------------------------------------------------------------------------
// GlfwWindow.cs
// sets up a glfw window for opengl 3.3 rendering. override UpdateFrame()
// --------------------------------------------------------------------------------

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

internal unsafe abstract class GlfwWindow
{
    protected Glfw glfw;
    protected GL gl;
    WindowHandle* window;

    protected uint screenWidth;
    protected uint screenHeight;

    double lastX = 0.0f;
    double lastY = 0.0f;

    double lastTime;

    protected Camera cam = new();

    public GlfwWindow()
    {
        glfw = Glfw.GetApi();
        glfw.Init();

        // set hints and create window
        glfw.WindowHint(WindowHintInt.ContextVersionMajor, 3);
        glfw.WindowHint(WindowHintInt.ContextVersionMinor, 3);
        glfw.WindowHint(WindowHintOpenGlProfile.OpenGlProfile, OpenGlProfile.Core);
        //glfw.WindowHint(WindowHintBool.Visible, false);

        window = glfw.CreateWindow(800, 600, "Parallax", null, null);
        glfw.MakeContextCurrent(window);
        glfw.SwapInterval(1);

        gl = GL.GetApi(glfw.GetProcAddress);

        // callbacks
        glfw.SetFramebufferSizeCallback(window, OnFramebufferSize);
        glfw.SetKeyCallback(window, (window, key, scancode, action, mods) =>
        {
            if (key == Keys.Escape && action == InputAction.Press)
            {
                ToggleMouseCapture(window);
            }
        });

        // set initial viewport
        glfw.GetFramebufferSize(window, out int width, out int height);
        OnFramebufferSize(null, width, height);
    }

    public abstract void UpdateFrame();

    public void Run()
    {
        gl.ClearColor(0.0f, 0.0f, 0.2f, 1f);
        gl.LineWidth(5);
        gl.PointSize(5);
        gl.Enable(EnableCap.DepthTest);

        lastTime = glfw.GetTime();

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();
            UpdateFrame();
            glfw.SwapBuffers(window);
        }

        // cleanup
        glfw.DestroyWindow(window);
        glfw.Terminate();
        glfw.Dispose();
    }

    // --------------------------------------------------------------------------------
    // callbacks
    // --------------------------------------------------------------------------------

    private void OnFramebufferSize(WindowHandle* window, int width, int height)
    {
        screenWidth = (uint)width;
        screenHeight = (uint)height;
        gl.Viewport(0, 0, (uint)width, (uint)height);
    }

    bool holdingMouse = false;
    private void ToggleMouseCapture(WindowHandle* window)
    {
        if (!holdingMouse)
        {
            glfw.GetCursorPos(window, out lastX, out lastY);
            glfw.SetInputMode(window, CursorStateAttribute.Cursor, CursorModeValue.CursorDisabled);
            holdingMouse = true;
        }
        else
        {
            glfw.SetInputMode(window, CursorStateAttribute.Cursor, CursorModeValue.CursorNormal);
            holdingMouse = false;
        }
    }

    protected Mat4 GetPerspective()
    {
        return Mat4.Perspective(MathF.PI / 2.0f, screenWidth / (float)screenHeight, 0.1f, 100.0f);
    }

    protected void UpdateCamera()
    {
        double now = glfw.GetTime();
        float dt = (float)(now - lastTime);
        lastTime = now;

        if (holdingMouse)
        {
            glfw.GetCursorPos(window, out double mx, out double my);
            float dx = (float)(mx - lastX);
            float dy = (float)(my - lastY);
            lastX = mx;
            lastY = my;
            cam.yaw -= dx * cam.sensitivity;
            cam.pitch -= dy * cam.sensitivity;
            cam.pitch = Math.Clamp(cam.pitch, -89.0f, 89.0f);
        }

        float speed = (glfw.GetKey(window, Keys.ShiftLeft) == (int)InputAction.Press)
            ? Camera.speedDefault * Camera.speedMultiplier
            : Camera.speedDefault;

        Vec3 camForward = cam.GetCameraForward();
        Vec3 worldUp = new Vec3(0f, 1f, 0f);
        Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

        float step = speed * dt;
        if (glfw.GetKey(window, Keys.W) == (int)InputAction.Press)
            cam.position += camForward * step;
        if (glfw.GetKey(window, Keys.S) == (int)InputAction.Press)
            cam.position -= camForward * step;
        if (glfw.GetKey(window, Keys.A) == (int)InputAction.Press)
            cam.position -= right * step;
        if (glfw.GetKey(window, Keys.D) == (int)InputAction.Press)
            cam.position += right * step;
        if (glfw.GetKey(window, Keys.Space) == (int)InputAction.Press)
            cam.position += worldUp * step;
        if (glfw.GetKey(window, Keys.ControlLeft) == (int)InputAction.Press)
            cam.position -= worldUp * step;
    }
}