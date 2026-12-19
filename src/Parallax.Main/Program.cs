//

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

internal static class Setup
{
    public static void Main()
    {
        var program = new Program();
        program.Run();
    }
}

internal unsafe class Program
{
    Glfw glfw;
    GL gl;
    WindowHandle* window;

    uint screenWidth;
    uint screenHeight;

    double lastX = 0.0f;
    double lastY = 0.0f;
    const float defaultSpeed = 1.0f;
    const float sensitivity = 0.1f;
    double lastTime;

    Vec3 camPosition = new Vec3(0f, 0f, 0f);
    float camYaw = 0.0f;
    float camPitch = 0.0f;

    // --------------------------------------------------------------------------------
    // constructor
    // --------------------------------------------------------------------------------

    public Program()
    {
        glfw = Glfw.GetApi();
        glfw.Init();

        // set hints and create window
        glfw.WindowHint(WindowHintInt.ContextVersionMajor, 3);
        glfw.WindowHint(WindowHintInt.ContextVersionMinor, 3);
        glfw.WindowHint(WindowHintOpenGlProfile.OpenGlProfile, OpenGlProfile.Core);
        glfw.WindowHint(WindowHintBool.Visible, false);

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

    // --------------------------------------------------------------------------------
    // run
    // --------------------------------------------------------------------------------

    public void Run()
    {
        glfw.ShowWindow(window);

        gl.ClearColor(0.0f, 0.0f, 0.2f, 1f);

        float planeSize = 10.0f;

        // Object3D cube = new Box(gl);
        Object3D plane = new Plane(gl, planeSize, planeSize, planeSize);
        Object3D sphere = new Sphere(gl, 5, 10f, 1f, new Vec3(0.5f, 0.0f, 0.0f));
        // Object3D sphere = new Sphere(gl, 2, 10, 0.05f);

        // cube.model = Mat4.Translation(0, 0, -3);
        plane.model = Mat4.Translation(0, 0.0f, -0);
        sphere.model = Mat4.Translation(0, 15.0f, -3);


        float xbuildings = 10;
        float zbuildings = 10;

        float spaceBetween = 0.1f;

        float buildingWidth = (planeSize - spaceBetween - (xbuildings * spaceBetween)) / xbuildings;
        float buildingDepth = (planeSize - spaceBetween - (zbuildings * spaceBetween)) / zbuildings;

        Console.WriteLine($"width {buildingWidth} depth {buildingDepth}");

        List<Object3D> buildings = [];
        for (int x = 0; x < xbuildings; x++)
        {
            for (int z = 0; z < zbuildings; z++)
            {
                float height = Random.Shared.NextSingle() * 5.0f;
                Object3D building = new Box(gl, buildingWidth/2, height, buildingDepth/2); // dimensions is fucked up
                // shift by half of plane, then add initial space, then how many spaces from past buildings
                // but, also shift by half of box
                building.model = Mat4.Translation((-planeSize/2) + spaceBetween + (x * spaceBetween) + (buildingWidth/2) + (x * buildingWidth),
                                                  height,
                                                  (-planeSize/2) + spaceBetween + (z * spaceBetween) + (buildingDepth/2) + (z * buildingDepth));
                buildings.Add(building);
            }
        }


        gl.LineWidth(5);
        gl.PointSize(5);
        gl.Enable(EnableCap.DepthTest);

        lastTime = glfw.GetTime();

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();
            UpdateCamera();

            gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            Vec3 camForward = GetCameraForward();
            Vec3 worldUp = new Vec3(0f, 1f, 0f);
            Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

            Mat4 view = Mat4.LookAt(camPosition, camPosition + camForward, new Vec3(0f, 1f, 0f));
            Mat4 projection = Mat4.Perspective(MathF.PI / 2.0f, screenWidth / (float)screenHeight, 0.1f, 100.0f);

            float t = (float)glfw.GetTime();
            // cube.model = Mat4.Translation(0, 0, -3) * Mat4.RotationY(t);

            // cube.Draw(gl, projection, view);
            // cube.DrawWireframe(gl, projection, view);
            // cube.DrawNormals(gl, projection, view);

            plane.Draw(gl, projection, view);
            plane.DrawWireframe(gl, projection, view);
            plane.DrawNormals(gl, projection, view);

            sphere.Draw(gl, projection, view);
            sphere.DrawWireframe(gl, projection, view);
            sphere.DrawNormals(gl, projection, view);

            foreach (var b in buildings)
            {
                b.Draw(gl, projection, view);
                // b.DrawWireframe(gl, projection, view);
                // b.DrawNormals(gl, projection, view);
            }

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

    // call after polling events
    private void UpdateCamera()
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
            camYaw -= dx * sensitivity;
            camPitch -= dy * sensitivity;
            camPitch = Math.Clamp(camPitch, -89.0f, 89.0f);
        }

        // speed multiplier
        float speed = (glfw.GetKey(window, Keys.ShiftLeft) == (int)InputAction.Press) ? defaultSpeed * 2 : defaultSpeed;

        Vec3 camForward = GetCameraForward();
        Vec3 worldUp = new Vec3(0f, 1f, 0f);
        Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

        float step = speed * dt;
        if (glfw.GetKey(window, Keys.W) == (int)InputAction.Press)
            camPosition += camForward * step;
        if (glfw.GetKey(window, Keys.S) == (int)InputAction.Press)
            camPosition -= camForward * step;
        if (glfw.GetKey(window, Keys.A) == (int)InputAction.Press)
            camPosition -= right * step;
        if (glfw.GetKey(window, Keys.D) == (int)InputAction.Press)
            camPosition += right * step;
        if (glfw.GetKey(window, Keys.Space) == (int)InputAction.Press)
            camPosition += worldUp * step;
        if (glfw.GetKey(window, Keys.ControlLeft) == (int)InputAction.Press)
            camPosition -= worldUp * step;
    }

    // --------------------------------------------------------------------------------
    // misc
    // --------------------------------------------------------------------------------

    private Vec3 GetCameraForward()
    {
        // need to get the cam forward vector from yaw and pitch

        // opengl's z exits screen, so we start looking toward -z, right is +x, up is +y
        // maybe 0 yaw and 0 pitch at default view?

        // yaw: positive opening is ccw
        //    * 0 means looking toward -z
        //    * 90 means looking toward -x
        //    * 180 means toward +z
        //    * 270 means toward +x

        // pitch:
        //    * 0 means looking horizontally
        //    * 90 means looking up
        //    * -90 means looking down

        // the forward vector is a unit vector. we can use unit
        // circle. so how to get components for vector?

        // so for horizontal plane: working with x and z.
        // yaw of 0 means toward -z, yaw of 90 means looking toward -x.
        // sin and cos could be helpful...
        //
        // so we start at cos(0) (100% of -z), and as we open ccw,
        // we get closer to 100% of -x (sin(90))...  so
        //
        // x and z components can be something like
        // z -> -cos(a)
        // x -> -sin(a)
        // if we follow this, for a yaw of 0
        // ->   -cos(0) yields -1 (for -z)
        // ->   -sin(0) yields 0 (from -x)
        // if yaw was something like 45:
        // ->   -cos(45) yields -0.707 (z component)
        // ->   -sin(45) yields -0.707 (x component)

        // then
        // float z = -MathF.Cos(camYaw * MathF.PI / 180.0f);
        // float x = -MathF.Sin(camYaw * MathF.PI / 180.0f);

        // and for pitch...  so default is 0, horizontal. pitch
        // can be measured ccw from -z toward +y
        // meaning, 0 pitch is default (100% of -z), and 90 pitch is 100 of +y
        //
        // z being -cos(a)
        // y being sin(a)
        //
        // but only component missing is y...
        //
        // but looking up, looks up regardless of yaw...
        // so we only need sin(a)?
        // sin(0) -> horizontal
        // sin(90) -> toward +y
        // sin(-90) -> toward -y
        float y = MathF.Sin(camPitch * MathF.PI / 180.0f);

        // but the z and x calculations only worked for a pitch of
        // 0. with pitch 0, the calculations work because the
        // slice of the sphere at height 0 uses the whole circle
        // slice. but pitch "elevates the plane" to a point in the
        // sphere where the slice is no longer the full diameter
        // circle. and the z and x calculations don't account for
        // that. the xz plane at that pitch would be outside the
        // sphere, so forward vector would not be unit

        // 0 pitch means 100% of the sphere diameter (at that
        // "slice"). and 90 pitch would mean 0% of the
        // diameter. it can't be linear because otherwise it
        // wouldnt be a sphere, it'd have some triangle shape.
        // we could try cos:
        // cos(0) -> slice at 100% of diameter
        // cos(90) -> slice at 0% of diameter
        // so we can use this cos as a factor of the calculation?
        float z = -MathF.Cos(camYaw * MathF.PI / 180.0f) * MathF.Cos(camPitch * MathF.PI / 180.0f);
        float x = -MathF.Sin(camYaw * MathF.PI / 180.0f) * MathF.Cos(camPitch * MathF.PI / 180.0f);

        return new Vec3(x, y, z);
    }
}