using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06___OOP.Ex01
{
    internal class _3DPoint : IComparable<_3DPoint>, ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public _3DPoint(int x)
        {
            X = x;

        }
        public _3DPoint(int x,int y) : this(x)
        {
            Y = y;
        }

        public _3DPoint(int x, int y, int z) : this(x,y)
        {
            Z = z;
        }


        override public string ToString()
        {
            return $"Point Coordinates: X: {X}, Y: {Y}, Z: {Z}";
        }

        public int CompareTo(_3DPoint? point)
        {
            if (point == null)
            {
                return 1; // null is considered less than any instance
            }
            return X > point.X ? -1 : Y > point.Y ? -1 : 1;


        }

        public object Clone()
        {
            return new _3DPoint(X, Y, Z);
        }
    }
}
