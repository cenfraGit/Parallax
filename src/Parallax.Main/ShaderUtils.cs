// --------------------------------------------------------------------------------
// ShaderUtils.cs
// methods for working with shaders
// --------------------------------------------------------------------------------

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

internal class ShaderUtils
{
    internal static uint CompileShader(GL gl, ShaderType shaderType, string sourcePath)
    {
        uint shader = gl.CreateShader(shaderType);
        gl.ShaderSource(shader, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, sourcePath)));
        gl.CompileShader(shader);

        gl.GetShader(shader, ShaderParameterName.CompileStatus, out int status);
        if (status != (int)GLEnum.True)
            throw new Exception($"Shader Compilation Error ({shaderType}, file ({sourcePath})): {gl.GetShaderInfoLog(shader)}");

        return shader;
    }

    internal static uint CreateProgram(GL gl,
                                       string sourcePathVertex,
                                       string? sourcePathGeometry,
                                       string sourcePathFragment)
    {
        uint program = gl.CreateProgram();

        uint vertexShader;
        uint? geometryShader = null;
        uint fragmentShader;

        vertexShader = CompileShader(gl, ShaderType.VertexShader, sourcePathVertex);
        fragmentShader = CompileShader(gl, ShaderType.FragmentShader, sourcePathFragment);

        gl.AttachShader(program, vertexShader);
        gl.AttachShader(program, fragmentShader);

        // optional shaders
        if (sourcePathGeometry is not null)
        {
            geometryShader = CompileShader(gl, ShaderType.GeometryShader, sourcePathGeometry);
            gl.AttachShader(program, (uint)geometryShader);
        }

        gl.LinkProgram(program);

        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);
        if (sourcePathGeometry is not null)
            gl.DeleteShader((uint)geometryShader!);

        gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out int status);
        if (status != (int)GLEnum.True)
            throw new Exception($"Program Linking Error: {gl.GetProgramInfoLog(program)}");

        return program;
    }
}