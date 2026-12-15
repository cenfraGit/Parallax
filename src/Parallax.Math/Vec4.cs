// vec4.cs

using System;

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

    public Vec4(Vec3 v, float w)
    {
        X = v.X;
        Y = v.Y;
        Z = v.Z;
        W = w;
    }

    public Vec4(float x, float y, float z, float w)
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

    public static Vec4 operator *(Vec4 v1, Vec4 v2)
    {
        return new Vec4(v1.X * v2.X, v1.Y * v2.Y, v1.Z * v2.Z, v1.W * v2.W);
    }
}