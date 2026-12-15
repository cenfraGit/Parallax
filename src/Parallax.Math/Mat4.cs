//

using System;
using System.IO;

namespace Parallax;

public unsafe struct Mat4
{
    public fixed float M[16];

    public Mat4()
    {
        for (int i = 0; i < 16; i++)
        {
            M[i] = i+1;
        }
    }

    public void Print()
    {
        // for (int i = 0; i < 16; i++)
        // {
        //     Console.Write($"{M[i]} ");
        // }
        // Console.WriteLine("");

        // for each row
        for (int i = 0; i < 4; i++)
        {
            Console.Write("[ ");
            // for each col
            for (int j = 0; j < 4; j++)
            {
                // Console.Write($"{M[(4*i)+j]} ");
                Console.Write($"{M[(4*j)+i]} ");
            }

            Console.WriteLine("]");
        }
    }
}