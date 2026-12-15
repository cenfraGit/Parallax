// vec4.cs

using System;
using System.IO;

namespace Parallax;

public unsafe struct Vec4
{
    public float X = 0.0f;
    public float Y = 0.0f;
    public float Z = 0.0f;
    public float W = 0.0f;

    public Vec4()
    {
    }

    public Vec4(float x, float y, float z, float w = 1.0f)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
}