// --------------------------------------------------------------------------------
// RenderObject.cs
// holds important data for rendering
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal abstract unsafe class RenderObject : Object3D
{
    public uint vao;
    public uint vbo;
    public uint vaoAxes;
    public uint vertexAmount;

    public float[]? vertices;

    public Dictionary<float, Vec3> positions = [];

    internal RenderObject()
    {
    }

    public void Init(GL gl)
    {
        if (vertices is null)
            throw new ArgumentException($"Tried to initialize object without vertices: {this.GetType()}");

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

        // axes
        // gl.GenVertexArrays(1, &vaoAxes);
        vaoAxes = gl.GenVertexArrays(1);
        gl.BindVertexArray(vaoAxes);

        uint vboAxes;
        gl.GenBuffers(1, &vboAxes);
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vboAxes);

        // vertex: position, color (normals ignored, using same default shader skipping layout=2)
        float[] axespoints = {
            0, 0, 0, 1, 0, 0,
            1, 0, 0, 1, 0, 0,
            0, 0, 0, 0, 1, 0,
            0, 1, 0, 0, 1, 0,
            0, 0, 0, 0, 0, 1,
            0, 0, 1, 0, 0, 1
        };

        gl.BufferData(BufferTargetARB.ArrayBuffer, (uint)(sizeof(float) * axespoints.Length), axespoints, BufferUsageARB.StaticDraw);

        uint strideAxes = 6 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, strideAxes, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, strideAxes, (void*)(3 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);
    }

    public virtual void AddPosition(float t, Vec3 position)
    {
        positions.Add(t, position);
    }

    // at time, will update the object attributes by using defining functions for attribute
    public void UpdateAt(float t)
    {
        Console.WriteLine($"current time is {t}");

        foreach (var p in positions)
        {
            if (t > p.Key)
                this.model = Mat4.Translation(p.Value.X, p.Value.Y, p.Value.Z);
        }
    }
}