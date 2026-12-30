// --------------------------------------------------------------------------------
// GlfwWindow.cs
// sets up a glfw window for opengl 3.3 rendering. override UpdateFrame()
// --------------------------------------------------------------------------------

using System;
using System.IO;
using System.Diagnostics;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;
using StbImageWriteSharp;

namespace Parallax;

internal unsafe abstract class GlfwWindow
{
    protected Glfw glfw;
    protected GL gl;
    WindowHandle* window;
    protected Scene scene;

    protected uint screenWidth;
    protected uint screenHeight;
    protected float near = 0.1f;
    protected float far = 10000.0f;

    double lastX = 0.0f;
    double lastY = 0.0f;

    double lastTime;

    protected Camera cam = new();

    const uint offW = 3840;
    const uint offH = 2160;
    uint fbo;

    public GlfwWindow()
    {
        glfw = Glfw.GetApi();
        glfw.Init();

        // set hints and create window
        glfw.WindowHint(WindowHintInt.ContextVersionMajor, 3);
        glfw.WindowHint(WindowHintInt.ContextVersionMinor, 3);
        glfw.WindowHint(WindowHintOpenGlProfile.OpenGlProfile, OpenGlProfile.Core);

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
            else if (key == Keys.U && action == InputAction.Press)
            {
                scene!.EnableRegular = !scene.EnableRegular;
            }
            else if (key == Keys.I && action == InputAction.Press)
            {
                scene!.EnableWireframe = !scene.EnableWireframe;
            }
            else if (key == Keys.O && action == InputAction.Press)
            {
                scene!.EnableNormals = !scene.EnableNormals;
            }
            else if (key == Keys.P && action == InputAction.Press)
            {
                scene!.EnableAxes = !scene.EnableAxes;
            }
            else if (key == Keys.C && action == InputAction.Press)
            {
                //FramebufferThing();
                RecordVideo();
            }
            else if (key == Keys.T && action == InputAction.Press)
            {
                // reset time
                glfw.SetTime(0);
            }
        });

        // set initial viewport
        glfw.GetFramebufferSize(window, out int width, out int height);
        OnFramebufferSize(null, width, height);

        // offscreen buffer
        fbo = gl.GenFramebuffer();
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);

        uint color = gl.GenRenderbuffer();
        gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, color);
        gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, InternalFormat.Rgba8, offW, offH);
        gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer,
                                   FramebufferAttachment.ColorAttachment0,
                                   RenderbufferTarget.Renderbuffer,
                                   color);

        uint depth = gl.GenRenderbuffer();
        gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, depth);
        gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer,
                               InternalFormat.DepthComponent24,
                               offW,
                               offH);
        gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer,
                                   FramebufferAttachment.DepthAttachment,
                                   RenderbufferTarget.Renderbuffer,
                                   depth);

        if (gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != GLEnum.FramebufferComplete)
            Console.WriteLine("fbo incomplete");

        gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
    }

    public abstract void UpdateFrame(float t);

    public void Run()
    {
        gl.ClearColor(0.0f, 0.0f, 0.0f, 1f);
        gl.LineWidth(5);
        gl.PointSize(5);
        gl.Enable(EnableCap.DepthTest);

        lastTime = glfw.GetTime();

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();
            UpdateFrame((float)glfw.GetTime());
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
        cam.projection = Mat4.Perspective(MathF.PI / 2.0f, screenWidth / (float)screenHeight, near, far);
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

        cam.UpdateView();
    }

    private void RenderToFbo(float t)
    {
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);
        gl.Viewport(0, 0, (uint)offW, (uint)offH);

        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        cam.projection = Mat4.Perspective(MathF.PI / 2.0f, offW / (float)offH, near, far);
        UpdateFrame(t);
    }

    private unsafe void ReadInto(byte[] pixels)
    {
        fixed (byte* p = pixels)
            gl.ReadPixels(0, 0, (uint)offW, (uint)offH,
                          PixelFormat.Rgba, PixelType.UnsignedByte, p);
    }

    private unsafe void RecordVideo()
    {
        // save original data for viewport
        glfw.GetFramebufferSize(window, out int ogwidth, out int ogheight);

        var psi = new ProcessStartInfo(
            "ffmpeg",
            $"-y -f rawvideo -pix_fmt rgba -s {offW}x{offH} -r 60 -i - " +
            "-vf vflip -c:v libx264 -crf 18 -pix_fmt yuv420p out.mp4") { RedirectStandardInput = true };

        using var ffmpeg = Process.Start(psi);
        var stdin = ffmpeg!.StandardInput.BaseStream;
        byte[] pixels = new byte[offW * offH * 4];

        float fps = 60;
        float seconds = 15;

        for (int frame = 0; frame < fps * seconds; frame++)
        {
            RenderToFbo(frame / fps);
            ReadInto(pixels);
            stdin.Write(pixels);
        }

        stdin.Close();
        ffmpeg.WaitForExit();
        Console.WriteLine("video done");

        // restore
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        OnFramebufferSize(null, ogwidth, ogheight);
    }

    private unsafe void FramebufferThing()
    {
        // save original data for viewport
        glfw.GetFramebufferSize(window, out int ogwidth, out int ogheight);

        byte[] pixels = new byte[offW * offH * 4];
        RenderToFbo(0);
        ReadInto(pixels);

        // restore
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        OnFramebufferSize(null, ogwidth, ogheight);
    }
}