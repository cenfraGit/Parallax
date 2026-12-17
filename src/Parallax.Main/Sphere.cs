// --------------------------------------------------------------------------------
// Sphere.cs
//
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Sphere : Object3D
{
    public Sphere(GL gl, float radius = 2.0f, float resAngle = 10.0f, float resHeight = 0.5f) : base(gl)
    {
        List<float> sphereVertices = [];

        // for (float i = -radius; i <= radius; i += 0.01f)
        //     for (float a = 0.0f; a < 360; a += res)
        //     {
        //         // its a right triangle:
        //         // our current height is the opposite
        //         // hypothenuse is the radius
        //         // WE NEED THE ADJACENT... which will be our radius at this height
        //         float adjacent = MathF.Sqrt(radius*radius - i*i);

        //         sphereVertices.Add(adjacent * MathF.Cos(a * MathF.PI / 180.0f));
        //         sphereVertices.Add(i); // height at this point
        //         sphereVertices.Add(adjacent * MathF.Sin(a * MathF.PI / 180.0f));
        //         sphereVertices.Add(0.5f);
        //         sphereVertices.Add(0.5f);
        //         sphereVertices.Add(0.5f);
        //         sphereVertices.Add(1.0f);
        //         sphereVertices.Add(0.0f);
        //         sphereVertices.Add(0.0f);
        //     }

        // need to create ccw triangles
        for (float i = -radius; i <= radius; i += resHeight)
            for (float a = 0.0f; a < 360; a += resAngle)
            {
                // its a right triangle:
                // our current height is the opposite
                // hypothenuse is the radius
                // WE NEED THE ADJACENT... which will be our radius at this height
                float adjacent = MathF.Sqrt(radius*radius - i*i);

                // this is our point
                sphereVertices.Add(adjacent * MathF.Cos(a * MathF.PI / 180.0f));
                sphereVertices.Add(i); // height at this point
                sphereVertices.Add(adjacent * MathF.Sin(a * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.5f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

                float newI = i + resHeight;
                float newA = a + resAngle;

                float adjacent2 = MathF.Sqrt(radius*radius - newI*newI);

                // first we'll render at same angle, but increased height
                sphereVertices.Add(adjacent2 * MathF.Cos(a * MathF.PI / 180.0f));
                sphereVertices.Add(newI);
                sphereVertices.Add(adjacent2 * MathF.Sin(a * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

                // then we render og height, but increased angle

                sphereVertices.Add(adjacent * MathF.Cos(newA * MathF.PI / 180.0f));
                sphereVertices.Add(i); // height at this point
                sphereVertices.Add(adjacent * MathF.Sin(newA * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

                // then another triangle. starting at og angle, new height

                sphereVertices.Add(adjacent2 * MathF.Cos(a * MathF.PI / 180.0f));
                sphereVertices.Add(newI);
                sphereVertices.Add(adjacent2 * MathF.Sin(a * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

                // new height, new angle
                sphereVertices.Add(adjacent2 * MathF.Cos(newA * MathF.PI / 180.0f));
                sphereVertices.Add(newI);
                sphereVertices.Add(adjacent2 * MathF.Sin(newA * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

                // og height, new a

                sphereVertices.Add(adjacent * MathF.Cos(newA * MathF.PI / 180.0f));
                sphereVertices.Add(i);
                sphereVertices.Add(adjacent * MathF.Sin(newA * MathF.PI / 180.0f));
                sphereVertices.Add(0.5f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(1.0f);
                sphereVertices.Add(0.0f);
                sphereVertices.Add(0.0f);

            }

        float[] vertices = sphereVertices.ToArray();

        gl.GenVertexArrays(1, out vao);
        gl.BindVertexArray(vao);

        gl.GenBuffers(1, out vbo);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * vertices.Length), vertices, BufferUsageARB.StaticDraw);

        uint stride = 9 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.VertexAttribPointer(2, 3, GLEnum.Float, false, stride, (void*)(6 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);
        gl.EnableVertexAttribArray(2);

        vertexAmount = (uint)(vertices.Length / 9);

        // ---------------------------------------------------- shaders

        uint vertexShader = gl.CreateShader(ShaderType.VertexShader);
        string vsource = File.ReadAllText("shaders/default.vs");
        gl.ShaderSource(vertexShader, vsource);
        gl.CompileShader(vertexShader);

        uint fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
        string fsource = File.ReadAllText("shaders/default.fs");
        gl.ShaderSource(fragmentShader, fsource);
        gl.CompileShader(fragmentShader);

        program = gl.CreateProgram();
        gl.AttachShader(program, vertexShader);
        gl.AttachShader(program, fragmentShader);
        gl.LinkProgram(program);

        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);

        DefaultLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(program, "uProjection"),
            View = gl.GetUniformLocation(program, "uView"),
            Model = gl.GetUniformLocation(program, "uModel")
        };
    }

    public override void Draw(GL gl, Mat4 projection, Mat4 view)
    {
        gl.UseProgram(program);
        SetRenderUniforms(gl, DefaultLocs, projection, view);

        gl.Enable(EnableCap.CullFace);
        gl.BindVertexArray(vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);
    }
}
