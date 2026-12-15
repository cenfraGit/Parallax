// column-major representation of matrix

using System;
using System.IO;

namespace Parallax;

public unsafe struct Mat4
{
    public fixed float M[16];

    // --------------------------------------------------------------------------------
    // constructor & indexer
    // --------------------------------------------------------------------------------

    public Mat4()
    {
    }

    // 0-based rows/cols
    public float this[int row, int col]
    {
        get => M[4 * col + row];
        set => M[4 * col + row] = value;
    }

    // returns column vector at index
    public Vec4 this[int idx]
    {
        get => new Vec4(this[0, idx], this[1, idx], this[2, idx], this[3, idx]);
        set
        {
            this[0, idx] = value.X;
            this[1, idx] = value.Y;
            this[2, idx] = value.Z;
            this[3, idx] = value.W;
        }
    }

    // --------------------------------------------------------------------------------
    // overloaded operators
    // --------------------------------------------------------------------------------

    public static Vec4 operator *(Mat4 m, Vec4 v)
    {
        float x = (m[0, 0] * v.X) + (m[0, 1] * v.Y) + (m[0, 2] * v.Z) + (m[0, 3] * v.W);
        float y = (m[1, 0] * v.X) + (m[1, 1] * v.Y) + (m[1, 2] * v.Z) + (m[1, 3] * v.W);
        float z = (m[2, 0] * v.X) + (m[2, 1] * v.Y) + (m[2, 2] * v.Z) + (m[2, 3] * v.W);
        float w = (m[3, 0] * v.X) + (m[3, 1] * v.Y) + (m[3, 2] * v.Z) + (m[3, 3] * v.W);
        return new Vec4(x, y, z, w);
    }

    public static Mat4 operator *(Mat4 a, Mat4 b)
    {
        Vec4 b0 = b[0];
        Vec4 b1 = b[1];
        Vec4 b2 = b[2];
        Vec4 b3 = b[3];

        Vec4 ab0 = a * b0;
        Vec4 ab1 = a * b1;
        Vec4 ab2 = a * b2;
        Vec4 ab3 = a * b3;

        Mat4 m = new();
        m[0] = ab0;
        m[1] = ab1;
        m[2] = ab2;
        m[3] = ab3;
        return m;
    }

    // --------------------------------------------------------------------------------
    // methods
    // --------------------------------------------------------------------------------

    public void Print()
    {
        for (int row = 0; row < 4; row++)
        {
            Console.Write("[ ");
            for (int col = 0; col < 4; col++)
                Console.Write($"{this[row, col]} ");
            Console.WriteLine("]");
        }
    }

    // --------------------------------------------------------------------------------
    // static matrices
    // --------------------------------------------------------------------------------

    public static Mat4 Identity()
    {
        var m = new Mat4();
        m[0, 0] = 1;
        m[1, 1] = 1;
        m[2, 2] = 1;
        m[3, 3] = 1;
        return m;
    }

    public static Mat4 Translation(float tx, float ty, float tz)
    {
        var m = Mat4.Identity();
        m[0, 3] = tx;
        m[1, 3] = ty;
        m[2, 3] = tz;
        m[3, 3] = 1;
        return m;
    }

    public static Mat4 Scale(float sx, float sy, float sz)
    {
        var m = Mat4.Identity();
        m[0, 0] = sx;
        m[1, 1] = sy;
        m[2, 2] = sz;
        m[3, 3] = 1;
        return m;
    }

    // uses rads
    public static Mat4 RotationX(float a)
    {
        var m = Mat4.Identity();
        m[1, 1] = MathF.Cos(a);
        m[1, 2] = -MathF.Sin(a);
        m[2, 1] = MathF.Sin(a);
        m[2, 2] = MathF.Cos(a);
        return m;
    }

    // uses rads
    public static Mat4 RotationY(float a)
    {
        var m = Mat4.Identity();
        m[0, 0] = MathF.Cos(a);
        m[0, 2] = MathF.Sin(a);
        m[2, 0] = -MathF.Sin(a);
        m[2, 2] = MathF.Cos(a);
        return m;
    }

    // uses rads
    public static Mat4 RotationZ(float a)
    {
        var m = Mat4.Identity();
        m[0, 0] = MathF.Cos(a);
        m[0, 1] = -MathF.Sin(a);
        m[1, 0] = MathF.Sin(a);
        m[1, 1] = MathF.Cos(a);
        return m;
    }

    public static Mat4 Perspective(float fov, float aspect, float near, float far)
    {
        var m = new Mat4();
        float f = 1 / MathF.Tan(fov / 2);
        m[0, 0] = f / aspect;
        m[1, 1] = f;
        m[2, 2] = (far + near) / (near - far);
        m[2, 3] = (2 * far * near) / (near - far);
        m[3, 2] = -1;
        return m;
    }

    public static Mat4 LookAt(Vec3 eye, Vec3 target, Vec3 wrld_up)
    {
        // target - eye yields vector toward target
        // I'm all about eye, give the rest of the vowels back
        Vec3 forward = Vec3.Normalize(target - eye);
        Vec3 right = Vec3.Normalize(Vec3.Cross(forward, wrld_up));
        Vec3 up = Vec3.Normalize(Vec3.Cross(right, forward));

        // vector as column applies to placement. view matrix is world
        // to camera (inverse which is transpose), so cols are rows

        var m = Mat4.Identity();
        m[0, 0] = right.X;
        m[0, 1] = right.Y;
        m[0, 2] = right.Z;
        m[1, 0] = up.X;
        m[1, 1] = up.Y;
        m[1, 2] = up.Z;
        m[2, 0] = -forward.X;
        m[2, 1] = -forward.Y;
        m[2, 2] = -forward.Z;

        // that's more teardrops, call me crybaby
        m[0, 3] = -Vec3.Dot(right, eye);
        m[1, 3] = -Vec3.Dot(up, eye);
        m[2, 3] = Vec3.Dot(forward, eye);

        return m;
    }
}