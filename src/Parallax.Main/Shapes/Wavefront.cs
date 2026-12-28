// --------------------------------------------------------------------------------
// Wavefront.cs
// obj parser
// --------------------------------------------------------------------------------

using System.Globalization;
using Silk.NET.OpenGL;

namespace Parallax;

internal sealed unsafe class Wavefront : RenderObject
{
    public Wavefront(string filePath, Vec3 color)
    {
        string contents = File.ReadAllText(filePath);
        string[] lines = contents.Split(["\r\n", "\n"], StringSplitOptions.None);

        List<List<float>> positions = [];
        List<List<float>> normals = [];

        List<float> verticesList = [];

        void AddCorner(string corner) // corner being "2/2/1"
        {
            var idx = corner.Split('/');
            // idx[0]: position, idx[1]: uv, idx[2]: normals
            // -1 because wavefront is 1 based
            List<float> p = positions[int.Parse(idx[0]) - 1];
            List<float> n = normals[int.Parse(idx[2]) - 1];

            // append positions
            verticesList.Add(p[0]);
            verticesList.Add(p[1]);
            verticesList.Add(p[2]);

            // append color
            verticesList.Add(color.X);
            verticesList.Add(color.Y);
            verticesList.Add(color.Z);

            // append normals
            verticesList.Add(n[0]);
            verticesList.Add(n[1]);
            verticesList.Add(n[2]);
        }

        foreach (var rawLine in lines)
        {
            string line = rawLine.Trim();

            // comment
            if (line.StartsWith("#")) continue;

            // positions
            if (line.StartsWith("v ")) //  && !line.StartsWith("vt") && !line.StartsWith("vn")
            {
                List<float> this_position = [];
                string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var t in tokens)
                {
                    if (float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatVal))
                    {
                        this_position.Add(floatVal);
                    }
                }
                positions.Add(this_position);
            }

            // uvs ignored for now

            // normals
            if (line.StartsWith("vn "))
            {
                List<float> this_normal = [];
                string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var t in tokens)
                {
                    if (float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatVal))
                    {
                        this_normal.Add(floatVal);
                    }
                }
                normals.Add(this_normal);
            }

            if (line.StartsWith("f "))
            {
                string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                // // triangle 1
                // AddCorner(tokens[1]);
                // AddCorner(tokens[2]);
                // AddCorner(tokens[3]);
                // // triangle 2
                // AddCorner(tokens[1]);
                // AddCorner(tokens[3]);
                // AddCorner(tokens[4]);

                for (int i = 2; i < tokens.Length - 1; i++)
                {
                    AddCorner(tokens[1]);
                    AddCorner(tokens[i]);
                    AddCorner(tokens[i + 1]);
                }
            }
        }

        vertices = verticesList.ToArray();
    }
}
