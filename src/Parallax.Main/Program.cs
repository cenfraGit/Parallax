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

        // ---------------------------------------------------- cube

        float[] vertices =
        {
                -0.5f, -0.5f,  0.5f,  1f, 0f, 0f,
                0.5f, -0.5f,  0.5f,  1f, 0f, 0f,
                0.5f,  0.5f,  0.5f,  1f, 0f, 0f,
                0.5f,  0.5f,  0.5f,  1f, 0f, 0f,
                -0.5f,  0.5f,  0.5f,  1f, 0f, 0f,
                -0.5f, -0.5f,  0.5f,  1f, 0f, 0f,

                0.5f, -0.5f, -0.5f,  0f, 1f, 0f,
                -0.5f, -0.5f, -0.5f,  0f, 1f, 0f,
                -0.5f,  0.5f, -0.5f,  0f, 1f, 0f,
                -0.5f,  0.5f, -0.5f,  0f, 1f, 0f,
                0.5f,  0.5f, -0.5f,  0f, 1f, 0f,
                0.5f, -0.5f, -0.5f,  0f, 1f, 0f,

                0.5f, -0.5f,  0.5f,  0f, 0f, 1f,
                0.5f, -0.5f, -0.5f,  0f, 0f, 1f,
                0.5f,  0.5f, -0.5f,  0f, 0f, 1f,
                0.5f,  0.5f, -0.5f,  0f, 0f, 1f,
                0.5f,  0.5f,  0.5f,  0f, 0f, 1f,
                0.5f, -0.5f,  0.5f,  0f, 0f, 1f,

                -0.5f, -0.5f, -0.5f,  1f, 1f, 0f,
                -0.5f, -0.5f,  0.5f,  1f, 1f, 0f,
                -0.5f,  0.5f,  0.5f,  1f, 1f, 0f,
                -0.5f,  0.5f,  0.5f,  1f, 1f, 0f,
                -0.5f,  0.5f, -0.5f,  1f, 1f, 0f,
                -0.5f, -0.5f, -0.5f,  1f, 1f, 0f,

                -0.5f,  0.5f,  0.5f,  0f, 1f, 1f,
                0.5f,  0.5f,  0.5f,  0f, 1f, 1f,
                0.5f,  0.5f, -0.5f,  0f, 1f, 1f,
                0.5f,  0.5f, -0.5f,  0f, 1f, 1f,
                -0.5f,  0.5f, -0.5f,  0f, 1f, 1f,
                -0.5f,  0.5f,  0.5f,  0f, 1f, 1f,

                -0.5f, -0.5f, -0.5f,  1f, 0f, 1f,
                0.5f, -0.5f, -0.5f,  1f, 0f, 1f,
                0.5f, -0.5f,  0.5f,  1f, 0f, 1f,
                0.5f, -0.5f,  0.5f,  1f, 0f, 1f,
                -0.5f, -0.5f,  0.5f,  1f, 0f, 1f,
                -0.5f, -0.5f, -0.5f,  1f, 0f, 1f,
        };

        // float[] vertices = GetSphereVertices(1.0f);

        uint vao;
        gl.GenVertexArrays(1, out vao);
        gl.BindVertexArray(vao);

        uint vbo;
        gl.GenBuffers(1, out vbo);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * vertices.Length), vertices, BufferUsageARB.StaticDraw);

        uint stride = 6 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);

        // ---------------------------------------------------- plane

        float planeX = 3.0f;
        float planeY = 3.0f;
        float planeZ = 3.0f;

        float px = planeX / 2;
        float py = planeY / 2;
        float pz = planeZ / 2;
        float[] verticesPlane =
        {
            -px, 0.0f, -pz, 1.0f, 1.0f, 1.0f,
            -px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, -pz, 1.0f, 1.0f, 1.0f,
            -px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, pz, 1.0f, 1.0f, 1.0f,
            px, 0.0f, -pz, 1.0f, 1.0f, 1.0f
        };

        uint vaoPlane;
        gl.GenVertexArrays(1, out vaoPlane);
        gl.BindVertexArray(vaoPlane);

        uint vboPlane;
        gl.GenBuffers(1, out vboPlane);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vboPlane);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * verticesPlane.Length), verticesPlane, BufferUsageARB.StaticDraw);

        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);

        // ---------------------------------------------------- shaders

        uint vertexShader = gl.CreateShader(ShaderType.VertexShader);
        string vsource = File.ReadAllText("shaders/default.vs");
        gl.ShaderSource(vertexShader, vsource);
        gl.CompileShader(vertexShader);

        uint fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
        string fsource = File.ReadAllText("shaders/default.fs");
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
        int viewLoc = gl.GetUniformLocation(program, "uView");
        int modelLoc = gl.GetUniformLocation(program, "uModel");

        gl.LineWidth(5);
        gl.PointSize(5);
        gl.Enable(EnableCap.DepthTest);

        double lastTime = glfw.GetTime();
        float defaultSpeed = 1.0f;
        float sensitivity = 0.1f;

        // loop
        while (!glfw.WindowShouldClose(window))
        {
            glfw.PollEvents();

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

            gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            gl.UseProgram(program);

            float t = (float)glfw.GetTime();
            Mat4 projection = Mat4.Perspective(MathF.PI / 2.0f, screenWidth / (float)screenHeight, 0.1f, 100.0f);
            // Mat4 model = Mat4.Translation(0, 0, -3) * Mat4.RotationY(t);
            Mat4 model = Mat4.Translation(0, 0, -3);

            Vec3 camForward = GetCameraForward();
            Vec3 worldUp = new Vec3(0f, 1f, 0f);
            Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

            // first update cam stuff, then build view matrix

            // speed multiplier
            float speed = (glfw.GetKey(window, Keys.ShiftLeft) == (int)InputAction.Press) ? defaultSpeed * 2 : defaultSpeed;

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

            Mat4 view = Mat4.LookAt(camPosition, camPosition + camForward, new Vec3(0f, 1f, 0f));

            gl.UniformMatrix4(projectionLoc, 1, false, projection.M);
            gl.UniformMatrix4(viewLoc, 1, false, view.M);
            gl.UniformMatrix4(modelLoc, 1, false, model.M);

            gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Fill);
            gl.BindVertexArray(vao);
            gl.Enable(EnableCap.CullFace);
            gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertices.Length / 6);

            gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
            gl.BindVertexArray(vaoPlane);
            gl.DrawArrays(GLEnum.Triangles, 0, (uint)verticesPlane.Length / 6);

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

    // --------------------------------------------------------------------------------
    // shapes
    // --------------------------------------------------------------------------------

    private float[] GetSphereVertices(float radius)
    {
        List<float> sphereVertices = [];

        for (float i = -radius; i <= radius; i += 0.01f)
            for (float a = 0.0f; a < 360; a += 10)
            {
                // its a right triangle:
                // our current height is the opposite
                // hypothenuse is the radius
                // WE NEED THE ADJACENT... which will be our radius at this height
                float adjacent = MathF.Sqrt(radius*radius - i*i);

                sphereVertices.Add(adjacent * MathF.Cos(a * MathF.PI / 180.0f));
                sphereVertices.Add(i); // height at this point
                sphereVertices.Add(adjacent * MathF.Sin(a * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.5f);
            }

        return sphereVertices.ToArray();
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