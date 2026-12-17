// --------------------------------------------------------------------------------
// Object3D.cs
// holds important data for rendering
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal abstract unsafe class Object3D
{
    public uint vao;
    public uint vbo;
    public uint program;
    public uint programWireframe;
    public uint vertexAmount;

    public int projectionLoc;
    public int viewLoc;
    public int modelLoc;

    public Mat4 model = Mat4.Identity();

    internal Object3D(GL gl)
    {
        // ---------------------------------------------------- wireframe shader

        uint vertexShader = gl.CreateShader(ShaderType.VertexShader);
        string vsource = File.ReadAllText("shaders/default.vs");
        gl.ShaderSource(vertexShader, vsource);
        gl.CompileShader(vertexShader);

        uint fragmentShader = gl.CreateShader(ShaderType.FragmentShader);
        string fsource = File.ReadAllText("shaders/wireframe.fs");
        gl.ShaderSource(fragmentShader, fsource);
        gl.CompileShader(fragmentShader);

        programWireframe = gl.CreateProgram();
        gl.AttachShader(programWireframe, vertexShader);
        gl.AttachShader(programWireframe, fragmentShader);
        gl.LinkProgram(programWireframe);

        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);
    }

    public abstract void Draw(GL gl, Mat4 projection, Mat4 view);

    public void DrawWireframe(GL gl, Mat4 projection, Mat4 view, float lineWidth = 1f)
    {
        gl.UseProgram(programWireframe);

        gl.UniformMatrix4(projectionLoc, 1, false, projection.M);
        gl.UniformMatrix4(viewLoc, 1, false, view.M);

        fixed (float* ptr = model.M)
        {
            gl.UniformMatrix4(modelLoc, 1, false, ptr);
        }

        gl.LineWidth(lineWidth);

        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
        gl.Disable(EnableCap.CullFace);
        gl.Disable(EnableCap.DepthTest);
        gl.BindVertexArray(vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)vertexAmount);

        // for next calls
        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Fill);
        gl.Enable(EnableCap.CullFace);
        gl.Enable(EnableCap.DepthTest);
    }
}