// --------------------------------------------------------------------------------
// Sphere.cs
//
// --------------------------------------------------------------------------------

using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Sphere : RenderObject
{
    public Sphere(float radius = 2.0f, float resAngle = 10.0f, float resHeight = 0.5f, Vec3? color = null)
    {
        List<float> sphereVertices = [];

        void AddSpherePoint(float radius, float height, float angle)
        {
            // used for normals too
            float x = radius * MathF.Cos(angle * MathF.PI / 180.0f);
            float y = height;
            float z = radius * MathF.Sin(angle * MathF.PI / 180.0f);

            // position
            sphereVertices.Add(x);
            sphereVertices.Add(y);
            sphereVertices.Add(z);

            if (color is not null && color is Vec3 c)
            {
                sphereVertices.Add(c.X);
                sphereVertices.Add(c.Y);
                sphereVertices.Add(c.Z);
            }
            else
            {
                sphereVertices.Add(x);
                sphereVertices.Add(y);
                sphereVertices.Add(z);
            }

            // normals
            sphereVertices.Add(x / radius);
            sphereVertices.Add(y / radius);
            sphereVertices.Add(z / radius);
        }

        for (float H = -radius; H <= radius; H += resHeight)
            for (float A = 0.0f; A < 360; A += resAngle)
            {
                // its a right triangle:
                // our current height is the opposite
                // hypothenuse is the radius
                // WE NEED THE ADJACENT... which will be our radius at this height
                float currentRadius = MathF.Sqrt(radius*radius - H*H);

                // need to create ccw triangles. the plan is to create
                // two triangles (quad) per set of 4 sphere vertices.
                // so we need next height, next angle, and radius above
                float nextH = H + resHeight;
                float nextA = A + resAngle;
                float nextRadius = MathF.Sqrt(radius*radius - nextH*nextH);

                // we'll add our current point
                AddSpherePoint(currentRadius, H, A);

                // then the same angle, but increased height
                AddSpherePoint(nextRadius, nextH, A);

                // then, og height, but increased angle
                AddSpherePoint(currentRadius, H, nextA);

                // then start again at same angle, increased height
                AddSpherePoint(nextRadius, nextH, A);

                // then, increased height, and new angle
                AddSpherePoint(nextRadius, nextH, nextA);

                // then og height, but increased angle
                AddSpherePoint(currentRadius, H, nextA);

                // you know these ho came to see me ball!
            }

        vertices = sphereVertices.ToArray();
    }
}
