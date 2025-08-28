using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Box
{
    enum BoxType
    {
        LilleBox,
        MellemBox,
        StorBox
    }
    internal class Box : IComparable<Box>
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public double Length { get; set; }
        public BoxType Type { get; set; }

        // Constructor with parameters
        public Box(double height, double width, double length, BoxType type)
        {
            Height = height;
            Width = width;
            Length = length;
            Type = type;
        }

        // Constructor without parameters
        public Box()
        {
            Height = 0;
            Width = 0;
            Length = 0;
            Type = BoxType.LilleBox;
        }

        // Override ToString, limits values to 2 decimal
        public override string ToString()
        {
            return $"Box - Height: {Height:F2} Width: {Width:F2} Length: {Length:F2} Type: {Type}";
        }

        // Calculates volume
        public double GetVolume()
        {
            return Height * Width * Length;
        }

        public static Box operator +(Box a, Box b)
        {
            // Add dimensions
            double newHeight = (a.Height + b.Height) * 0.95; // 5% loss
            double newWidth = (a.Width + b.Width) * 0.95;
            double newLength = (a.Length + b.Length) * 0.95;

            // Determine new BoxType
            BoxType newType;

            if (a.Type == BoxType.LilleBox && b.Type == BoxType.LilleBox)
            {
                newType = BoxType.MellemBox;
            }
            else
            {
                newType = BoxType.StorBox;
            }

            // Return new Box
            return new Box(newHeight, newWidth, newLength, newType);
        }

        // Compares boxes by volume
        public int CompareTo(Box? other)
        {
            // If the other box is null, we return 1 to indicate that this box is greater.
            if (other == null) 
            {
                return 1;
            }

            double thisVolume = this.GetVolume();
            double otherVolume = other.GetVolume();

            return thisVolume.CompareTo(otherVolume);
        }
    }
}
