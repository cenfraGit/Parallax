// --------------------------------------------------------------------------------
// Program.cs
// just draws scene. holds Main
// --------------------------------------------------------------------------------

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

internal unsafe class Program : GlfwWindow
{
    public static void Main()
    {
        var program = new Program();
        program.Run();
    }

    public Program() : base()
    {
        Scene scene = new Scene(gl, cam);

        RenderObject obj = new Wavefront("Assets/angel.obj", new Vec3(0.5f, 0.5f, 0.5f));

        scene.Add(obj);

        cam.AddKeyframe(0.0f, new Vec3(0.0f, 30.0f, 5.0f), 0, 0);
        cam.AddKeyframe(5.0f, new Vec3(1.0f, 80.0f, 5.0f), 360, 0);
        cam.AddKeyframe(15.0f, new Vec3(1.0f, 80.0f, 5.0f), 0, 0);

        this.scene = scene;
    }

    public override void UpdateFrame(float t)
    {
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        UpdateCamera();

        scene.UpdateObjects(t);
        scene.Draw();
    }
}