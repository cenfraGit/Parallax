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
        for (int i = 0; i < 16; i++)
        {
            M[i] = i+1;
        }
    }

    // 0-based rows/cols
    public float this[int row, int col]
    {
        get => M[4 * col + row];
        set => M[4 * col + row] = value;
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
}