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

    // RenderObject plane;
    // RenderObject sphere;
    // List<RenderObject> buildings;

    Scene scene;
    RenderObject box;
    RenderObject sphere;

    public Program() : base()
    {
        // float planeSize = 10.0f;
        // plane = new Plane(gl, cam, planeSize, planeSize, planeSize);
        // sphere = new Sphere(gl, cam, 5, 10f, 1f, new Vec3(0.5f, 0.0f, 0.0f));

        // plane.model = Mat4.Translation(0, 0.0f, -0);
        // sphere.model = Mat4.Translation(0, 15.0f, -3);

        // float xbuildings = 14;
        // float zbuildings = 14;

        // float spaceBetween = 0.2f;

        // float buildingWidth = (planeSize - spaceBetween - (xbuildings * spaceBetween)) / xbuildings;
        // float buildingDepth = (planeSize - spaceBetween - (zbuildings * spaceBetween)) / zbuildings;

        // buildings = [];
        // for (int x = 0; x < xbuildings; x++)
        // {
        //     for (int z = 0; z < zbuildings; z++)
        //     {
        //         float height = Random.Shared.NextSingle() * 10.0f;
        //         RenderObject building = new Box(gl, cam, buildingWidth, height, buildingDepth);
        //         building.model = Mat4.Translation(-planeSize/2 + buildingWidth/2 + (x * spaceBetween) + spaceBetween + (x * buildingWidth),
        //                                           height/2,
        //                                           -planeSize/2 + buildingDepth/2 + (z * spaceBetween) + spaceBetween + (z * buildingDepth));
        //         buildings.Add(building);
        //     }
        // }

        scene = new Scene(gl, cam);

        box = new Box(1, 1, 1);
        sphere = new Sphere(1f, 10f, 0.1f, new Vec3(0.5f, 0.0f, 0.0f));

        scene.Add(box);
        scene.Add(sphere);

        box.AddKeyframe(0.0f, new Vec3(0.0f, 0.0f, 0.0f));
        box.AddKeyframe(2.0f, new Vec3(1.0f, 1.0f, 0.0f));
        box.AddKeyframe(4.0f, new Vec3(2.0f, 0.0f, 0.0f));
        box.AddKeyframe(6.0f, new Vec3(3.0f, 1.0f, 0.0f));

        cam.AddKeyframe(0.0f, new Vec3(0.0f, 0.0f, 5.0f), 0, 0);
        cam.AddKeyframe(2.0f, new Vec3(1.0f, 1.0f, 5.0f), 0, 0);
        cam.AddKeyframe(4.0f, new Vec3(1.0f, 1.0f, 5.0f), 20, 100);
        cam.AddKeyframe(6.0f, new Vec3(1.0f, 1.0f, 5.0f), 0, 0);
        cam.AddKeyframe(10.0f, new Vec3(1.0f, 1.0f, 5.0f), 360, 0);
    }

    public override void UpdateFrame(float t)
    {
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        UpdateCamera();

        // float a = (float)glfw.GetTime();
        box.model = Mat4.Translation(MathF.Cos(t), 1.0f, -2.0f) * Mat4.RotationY(t * 0.6f);
        sphere.model = Mat4.Translation(MathF.Cos(t), 0.0f, -2.0f) * Mat4.RotationY(t * 0.6f);;

        scene.UpdateObjects(t);
        scene.Draw();
    }
}