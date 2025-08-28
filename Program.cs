using System;
using System.Collections.Generic;

namespace Box
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create box objects using parameterized constructor
            Box box1 = new Box(2, 3, 4, BoxType.LilleBox);
            Box box2 = new Box(1.5, 2.5, 3.5, BoxType.LilleBox);

            // Create box object using default constructor
            Box box3 = new Box();

            Console.WriteLine("Before setting properties: " + box3);

            box3.Height = 1.0;
            box3.Width = 1.5;
            box3.Length = 2.0;
            box3.Type = BoxType.MellemBox;

            Console.WriteLine("After setting properties: " + box3);

            // Add two boxes together
            Box combinedBox = box1 + box2;

            // Output all boxes using ToString()
            Console.WriteLine("\nBox 1: " + box1);
            Console.WriteLine("Box 2: " + box2);
            Console.WriteLine("Box 3: " + box3);
            Console.WriteLine("Combined Box (Box 1 + Box 2): " + combinedBox);

            Console.ReadKey();
        }
    }
}
