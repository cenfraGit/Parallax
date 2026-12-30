// --------------------------------------------------------------------------------
// Scene.cs

// the scene will hold a list of objects to draw, plus data used by
// shaders (like cam pos and light positions)
// --------------------------------------------------------------------------------

using System;
using Silk.NET.OpenGL;

namespace Parallax;

internal unsafe class Scene
{
    private GL gl;
    private Camera cam;
    public List<RenderObject> RenderObjects = [];

    public Vec3 lightPosition = new Vec3(10.0f, 10.0f, 10.0f);
    public Vec3 lightColor = new Vec3(1.0f, 1.0f, 1.0f);

    public uint programDefault;
    public uint programWireframe;
    public uint programNormals;

    public struct UniformLocs { public int Projection, View, Model; }
    public UniformLocs DefaultLocs;
    public UniformLocs WireframeLocs;
    public UniformLocs NormalsLocs;

    public int enableLightingLoc;
    public int lightPosLoc;
    public int lightColLoc;
    public int camPosLoc;

    public bool EnableRegular = true;
    public bool EnableWireframe = false;
    public bool EnableNormals = false;
    public bool EnableAxes = false;

    public Scene(GL gl, Camera cam)
    {
        this.gl = gl;
        this.cam = cam;

        // ---------------------------------------------------- default shaders

        this.programDefault = ShaderUtils.CreateProgram(gl, "shaders/default.vs", null, "shaders/default.fs");

        this.DefaultLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(programDefault, "uProjection"),
            View = gl.GetUniformLocation(programDefault, "uView"),
            Model = gl.GetUniformLocation(programDefault, "uModel")
        };

        this.enableLightingLoc = gl.GetUniformLocation(programDefault, "uEnableLighting");
        this.lightPosLoc = gl.GetUniformLocation(programDefault, "uLightPos");
        this.lightColLoc = gl.GetUniformLocation(programDefault, "uLightCol");
        this.camPosLoc = gl.GetUniformLocation(programDefault, "uCamPos");

        // ---------------------------------------------------- wireframe shader

        this.programWireframe = ShaderUtils.CreateProgram(gl, "shaders/default.vs", null, "shaders/wireframe.fs");

        this.WireframeLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(programWireframe, "uProjection"),
            View = gl.GetUniformLocation(programWireframe, "uView"),
            Model = gl.GetUniformLocation(programWireframe, "uModel")
        };

        // ---------------------------------------------------- normals shader

        this.programNormals = ShaderUtils.CreateProgram(gl, "shaders/normals.vs", "shaders/normals.gs", "shaders/normals.fs");

        this.NormalsLocs = new UniformLocs
        {
            Projection = gl.GetUniformLocation(programNormals, "uProjection"),
            View = gl.GetUniformLocation(programNormals, "uView"),
            Model = gl.GetUniformLocation(programNormals, "uModel")
        };
    }

    public unsafe void SetRenderUniforms(RenderObject renderObject,
                                         UniformLocs locs,
                                         Mat4 projection,
                                         Mat4 view)
    {
        gl.UniformMatrix4(locs.Projection, 1, false, projection.M);
        gl.UniformMatrix4(locs.View, 1, false, view.M);
        fixed (float* ptr = renderObject.model.M)
            gl.UniformMatrix4(locs.Model, 1, false, ptr);

        // light positions
        gl.Uniform3(lightPosLoc, lightPosition.X, lightPosition.Y, lightPosition.Z);
        gl.Uniform3(lightColLoc, lightColor.X, lightColor.Y, lightColor.Z);

        // cam position
        gl.Uniform3(camPosLoc, cam.position.X, cam.position.Y, cam.position.Z);
    }

    private void DrawRegular(RenderObject renderObject)
    {
        gl.UseProgram(programDefault);
        SetRenderUniforms(renderObject, DefaultLocs, cam.projection, cam.view);
        gl.Uniform1(enableLightingLoc, 1);

        gl.BindVertexArray(renderObject.vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)renderObject.vertexAmount);
    }

    private void DrawWireframe(RenderObject renderObject, float lineWidth = 1f)
    {
        gl.UseProgram(programWireframe);
        SetRenderUniforms(renderObject, WireframeLocs, cam.projection, cam.view);

        gl.LineWidth(lineWidth);

        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Line);
        gl.Disable(EnableCap.CullFace);
        gl.Disable(EnableCap.DepthTest);
        gl.BindVertexArray(renderObject.vao);
        gl.DrawArrays(GLEnum.Triangles, 0, (uint)renderObject.vertexAmount);

        // for next calls
        gl.PolygonMode(GLEnum.FrontAndBack, GLEnum.Fill);
        gl.Enable(EnableCap.CullFace);
        gl.Enable(EnableCap.DepthTest);
    }

    private void DrawNormals(RenderObject renderObject, float lineWidth = 1f)
    {
        gl.UseProgram(programNormals);
        SetRenderUniforms(renderObject, NormalsLocs, cam.projection, cam.view);

        gl.LineWidth(lineWidth);

        gl.BindVertexArray(renderObject.vao);
        gl.DrawArrays(GLEnum.Points, 0, (uint)renderObject.vertexAmount);
    }

    private void DrawAxes(RenderObject renderObject, float lineWidth = 1f)
    {
        gl.UseProgram(programDefault);
        SetRenderUniforms(renderObject, DefaultLocs, cam.projection, cam.view);

        gl.Uniform1(enableLightingLoc, 0);

        gl.LineWidth(lineWidth);
        gl.Disable(EnableCap.CullFace);
        gl.Disable(EnableCap.DepthTest);

        gl.BindVertexArray(renderObject.vaoAxes);
        gl.DrawArrays(GLEnum.Lines, 0, (uint)6);

        gl.Enable(EnableCap.CullFace);
        gl.Enable(EnableCap.DepthTest);
    }

    public void Add(RenderObject renderObject)
    {
        renderObject.Init(gl);
        this.RenderObjects.Add(renderObject);
    }

    public void UpdateObjects(float t)
    {
        cam.UpdateAt(t);
        foreach (var obj in this.RenderObjects)
        {
            obj.UpdateAt(t);
        }
    }

    public void Draw()
    {
        foreach (RenderObject renderObject in RenderObjects)
        {
            if (EnableRegular) DrawRegular(renderObject);
            if (EnableWireframe) DrawWireframe(renderObject);
            if (EnableNormals) DrawNormals(renderObject);
            if (EnableAxes) DrawAxes(renderObject);
        }
    }
}