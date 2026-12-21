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

    Object3D plane;
    Object3D sphere;
    List<Object3D> buildings;

    public Program() : base()
    {
        float planeSize = 10.0f;
        plane = new Plane(gl, planeSize, planeSize, planeSize);
        sphere = new Sphere(gl, 5, 10f, 1f, new Vec3(0.5f, 0.0f, 0.0f));

        plane.model = Mat4.Translation(0, 0.0f, -0);
        sphere.model = Mat4.Translation(0, 15.0f, -3);

        float xbuildings = 14;
        float zbuildings = 14;

        float spaceBetween = 0.2f;

        float buildingWidth = (planeSize - spaceBetween - (xbuildings * spaceBetween)) / xbuildings;
        float buildingDepth = (planeSize - spaceBetween - (zbuildings * spaceBetween)) / zbuildings;

        buildings = [];
        for (int x = 0; x < xbuildings; x++)
        {
            for (int z = 0; z < zbuildings; z++)
            {
                float height = Random.Shared.NextSingle() * 10.0f;
                Object3D building = new Box(gl, buildingWidth, height, buildingDepth);
                building.model = Mat4.Translation(-planeSize/2 + buildingWidth/2 + (x * spaceBetween) + spaceBetween + (x * buildingWidth),
                                                  height/2,
                                                  -planeSize/2 + buildingDepth/2 + (z * spaceBetween) + spaceBetween + (z * buildingDepth));
                buildings.Add(building);
            }
        }
    }

    public override void UpdateFrame()
    {
        UpdateCamera();

        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        Vec3 camForward = GetCameraForward();
        Vec3 worldUp = new Vec3(0f, 1f, 0f);
        Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

        Mat4 view = Mat4.LookAt(camPosition, camPosition + camForward, new Vec3(0f, 1f, 0f));
        Mat4 projection = Mat4.Perspective(MathF.PI / 2.0f, screenWidth / (float)screenHeight, 0.1f, 100.0f);

        float t = (float)glfw.GetTime();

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
    }
}