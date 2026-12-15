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

    // --------------------------------------------------------------------------------
    // overloads
    // --------------------------------------------------------------------------------

    public static Vec4 operator +(Vec4 v1, Vec4 v2)
    {
        return new Vec4(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z, v1.W + v2.W);
    }

    public static Vec4 operator -(Vec4 v1, Vec4 v2)
    {
        return new Vec4(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z, v1.W - v2.W);
    }

    // scale
    public static Vec4 operator *(float s, Vec4 v)
    {
        return new Vec4(s * v.X, s * v.Y, s * v.Z, s * v.W);
    }

    // dot product
    public static float operator *(Vec4 v1, Vec4 v2)
    {
        return (v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z + v1.W * v2.W);
    }

    public static Vec4 Cross(Vec4 v1, Vec4 v2)
    {
        float ci = (v1.Y * v2.Z) - (v1.Z * v2.Y);
        float cj = (v1.X * v2.Z) - (v1.Z * v2.X);
        float ck = (v1.X * v2.Y) - (v1.Y * v2.X);
        return new Vec4(ci, -cj, ck, 0.0f);
    }

    public static Vec4 Normalize(Vec4 v)
    {
        float l = MathF.Sqrt((v.X * v.X + v.Y * v.Y + v.Z * v.Z + v.W * v.W));
        return new Vec4(v.X / l, v.Y / l, v.Z / l, v.W / l);
    }

}