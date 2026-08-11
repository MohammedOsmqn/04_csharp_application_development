using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sess04_classes_and_methods
{
    /// <summary>
    /// The Rectangle Class will be used to create  a Rectangle object
    /// </summary>
    public class Rect
    {
        // Fields 
        private uint length;
        private uint width;

        public Rect()
        {
            this.length = 0;
            this.width = 0;
        }

        public Rect(uint length, uint width)
        {
            this.length = length;
            this.width = width;

        }
        public uint Getlength()
        {
            return this.length;
        }

        public void Setlength(uint length)
        {
            this.length = length;
        }
        public uint Getwidth()
        {
            return this.width;
        }
        public void Setwidth(uint width)
        {
            this.width = width;
        }

        public ulong CalcArea()
        { return this.length * this.width; }

        public ulong CalcPerimeter()
        { return 2 * (this.length + this.width); }

        public override string ToString()
        {
        return $"Rectangle Dimensions" +
        $"\n----------------------------------" +
        $"\nLength: {this.Getlength()}" +
        $"\nWidth: {this.Getwidth()}" +
        $"\nArea: {this.CalcArea()}" +
        $"\nPerimeter: {this.CalcPerimeter()}" +
        $"\n-----------------------------------\n";
        }










    }
}