// --------------------------------------------------------------------------------
// Object3D.cs
// holds important data for rendering
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal abstract class Object3D
{
    public uint vao;
    public uint vbo;
    public uint program;
    public uint vertexAmount;

    public int projectionLoc;
    public int viewLoc;
    public int modelLoc;

    public Mat4 model = Mat4.Identity();

    public abstract void Draw(GL gl, Mat4 projection, Mat4 view);
}