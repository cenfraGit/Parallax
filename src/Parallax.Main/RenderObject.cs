// --------------------------------------------------------------------------------
// RenderObject.cs
// holds important data for rendering
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal abstract unsafe class RenderObject : Object3D
{
    protected GL gl;
    protected Camera cam;

    public uint vao;
    public uint vbo;
    public uint program;
    public uint programWireframe;
    public uint programNormals;
    public uint vertexAmount;

    uint vaoAxes;

    public struct UniformLocs { public int Projection, View, Model; }
    public UniformLocs DefaultLocs;
    public UniformLocs WireframeLocs;
    public UniformLocs NormalsLocs;

    internal RenderObject(GL gl, Camera cam)
    {
        this.gl = gl;
        this.cam = cam;

        // ---------------------------------------------------- default shaders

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

        // ---------------------------------------------------- wireframe shader

        uint vsWireframe = gl.CreateShader(ShaderType.VertexShader);
        gl.ShaderSource(vsWireframe, File.ReadAllText("shaders/default.vs"));
        gl.CompileShader(vsWireframe);

        uint fsWireframe = gl.CreateShader(ShaderType.FragmentShader);
        gl.ShaderSource(fsWireframe, File.ReadAllText("shaders/wireframe.fs"));
        gl.CompileShader(fsWireframe);

        programWireframe = gl.CreateProgram();
        gl.AttachShader(programWireframe, vsWireframe);
        gl.AttachShader(programWireframe, fsWireframe);
        gl.LinkProgram(programWireframe);

        gl.DeleteShader(vsWireframe);
        gl.DeleteShader(fsWireframe);

        WireframeLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(programWireframe, "uProjection"),
            View = gl.GetUniformLocation(programWireframe, "uView"),
            Model = gl.GetUniformLocation(programWireframe, "uModel")
        };

        // ---------------------------------------------------- normals shader

        uint vsNormals = gl.CreateShader(ShaderType.VertexShader);
        gl.ShaderSource(vsNormals, File.ReadAllText("shaders/normals.vs"));
        gl.CompileShader(vsNormals);

        uint gsNormals = gl.CreateShader(ShaderType.GeometryShader);
        gl.ShaderSource(gsNormals, File.ReadAllText("shaders/normals.gs"));
        gl.CompileShader(gsNormals);

        uint fsNormals = gl.CreateShader(ShaderType.FragmentShader);
        gl.ShaderSource(fsNormals, File.ReadAllText("shaders/normals.fs"));
        gl.CompileShader(fsNormals);

        programNormals = gl.CreateProgram();
        gl.AttachShader(programNormals, vsNormals);
        gl.AttachShader(programNormals, gsNormals);
        gl.AttachShader(programNormals, fsNormals);
        gl.LinkProgram(programNormals);

        gl.DeleteShader(vsNormals);
        gl.DeleteShader(fsNormals);

        NormalsLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(programNormals, "uProjection"),
            View = gl.GetUniformLocation(programNormals, "uView"),
            Model = gl.GetUniformLocation(programNormals, "uModel")
        };

        // ---------------------------------------------------- local axes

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

        uint stride = 6 * sizeof(float);
        gl.VertexAttribPointer(0, 3, GLEnum.Float, false, stride, (void*)0);
        gl.VertexAttribPointer(1, 3, GLEnum.Float, false, stride, (void*)(3 * sizeof(float)));
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);
    }

    public unsafe void SetRenderUniforms(UniformLocs locs, Mat4 projection, Mat4 view)
    {
        gl.UniformMatrix4(locs.Projection, 1, false, projection.M);
        gl.UniformMatrix4(locs.View, 1, false, view.M);
        fixed (float* ptr = model.M)
            gl.UniformMatrix4(locs.Model, 1, false, ptr);
    }

    public abstract void Draw();

    public void DrawWireframe(float lineWidth = 1f)
    {
        gl.UseProgram(programWireframe);
        SetRenderUniforms(WireframeLocs, cam.projection, cam.view);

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

    public void DrawNormals(float lineWidth = 1f)
    {
        gl.UseProgram(programNormals);
        SetRenderUniforms(NormalsLocs, cam.projection, cam.view);

        gl.LineWidth(lineWidth);

        gl.BindVertexArray(vao);
        gl.DrawArrays(GLEnum.Points, 0, (uint)vertexAmount);
    }

    public void DrawAxes(float lineWidth = 1f)
    {
        gl.UseProgram(program);
        SetRenderUniforms(DefaultLocs, cam.projection, cam.view);

        gl.LineWidth(lineWidth);
        gl.Disable(EnableCap.CullFace);
        gl.Disable(EnableCap.DepthTest);

        gl.BindVertexArray(vaoAxes);
        gl.DrawArrays(GLEnum.Lines, 0, (uint)6);

        gl.Enable(EnableCap.CullFace);
        gl.Enable(EnableCap.DepthTest);
    }
}