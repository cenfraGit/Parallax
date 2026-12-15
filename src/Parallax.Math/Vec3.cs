// vec3.cs

using System;

namespace Parallax;

public struct Vec3
{
    public float X = 0.0f;
    public float Y = 0.0f;
    public float Z = 0.0f;

    public Vec3()
    {
    }

    public Vec3(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    // --------------------------------------------------------------------------------
    // overloads
    // --------------------------------------------------------------------------------

    public static Vec3 operator +(Vec3 v1, Vec3 v2)
    {
        return new Vec3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
    }

    public static Vec3 operator -(Vec3 v1, Vec3 v2)
    {
        return new Vec3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
    }

    public static Vec3 operator -(Vec3 v)
    {
        return new Vec3(-v.X, -v.Y, -v.Z);
    }

    public static Vec3 operator *(Vec3 v1, Vec3 v2)
    {
        return new Vec3(v1.X * v2.X, v1.Y * v2.Y, v1.Z * v2.Z);
    }

    // scale
    public static Vec3 operator *(float s, Vec3 v) => new Vec3(s * v.X, s * v.Y, s * v.Z);
    public static Vec3 operator *(Vec3 v, float s) => new Vec3(s * v.X, s * v.Y, s * v.Z);

    public static float Dot(Vec3 v1, Vec3 v2)
    {
        return (v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z);
    }

    public static Vec3 Cross(Vec3 v1, Vec3 v2)
    {
        float ci = (v1.Y * v2.Z) - (v1.Z * v2.Y);
        float cj = (v1.X * v2.Z) - (v1.Z * v2.X);
        float ck = (v1.X * v2.Y) - (v1.Y * v2.X);
        return new Vec3(ci, -cj, ck);
    }

    public static float Length(Vec3 v)
    {
        return MathF.Sqrt((v.X * v.X + v.Y * v.Y + v.Z * v.Z));
    }

    public static Vec3 Normalize(Vec3 v)
    {
        float l = Length(v);
        return new Vec3(v.X / l, v.Y / l, v.Z / l);
    }
}