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

    List<KeyFrame> keyframes = [];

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
        keyframes.Add(new KeyFrame(t, position));
    }

    public void UpdateAt(float t)
    {
        // Console.WriteLine($"current time is {t}");

        // we'll assume that keyframes are sorted by time, ascending.
        // then, we'll find the keyframe above where we're at at "t".
        // then we'll interpolate between that keyframe's position and
        // the very next one?

        // if current keyframe is at 5, and next one is at 7:
        // let's say time is 6...

        int i; // found keyframe index
        for (i = 0; i < keyframes.Count; i++)
        {
            // if this time is greater than the keyframes time, means
            // we found the bottom match
            if (t < keyframes[i].Time)
                break;
        }
        i--; // ... found upper match?

        // if no next keyframe, return.
        // [0, 1, 2]. last is (i=2). count is 3.
        // if next index is geq than count return?
        if (i+1 >= keyframes.Count) return;

        // keyframes in range:
        KeyFrame k1 = keyframes[i];
        KeyFrame k2 = keyframes[i+1];

        // now interpolate linearly for X, Y and Z

        // so say:
        // keyframe1 is (t: 10, posX is 20)
        // keyframe2 is (t: 15, posX is 25)

        // then
        // 10 -> 20
        // 15 -> 25
        // slope: (25-20)/(15-10) = 5/5 = 1t
        // then for y-intersect:
        // 1*10 + b = 20
        // b = 20 - 10 = 10
        // so in this example, 1t + 10

        // so t is horizontal, vertical is the component value

        // x component
        float slopeX = (k2.Position.X - k1.Position.X) / (k2.Time - k1.Time);
        float interceptVerticalX = k1.Position.X - (slopeX*k1.Time);
        float x = slopeX * t + interceptVerticalX;

        // y component
        float slopeY = (k2.Position.Y - k1.Position.Y) / (k2.Time - k1.Time);
        float interceptVerticalY = k1.Position.Y - (slopeY*k1.Time);
        float y = slopeY * t + interceptVerticalY;

        // z component
        float slopeZ = (k2.Position.Z - k1.Position.Z) / (k2.Time - k1.Time);
        float interceptVerticalZ = k1.Position.Z - (slopeZ*k1.Time);
        float z = slopeZ * t + interceptVerticalZ;

        this.model = Mat4.Translation(x, y, z);
    }
}

public struct KeyFrame(float time, Vec3 position)
{
    public float Time = time;
    public Vec3 Position = position;
}