using System;
namespace OOPLAST_ASSIGNMENT
{
    internal class rectangle
    {
        public int height {  get; set; }
        public int width { get; set; }

        public rectangle() 
        { 
            width = 0;
            height = 0;
        }
        public rectangle(int width, int height)
        {
            this.width = width;
            this.height = height;
        }
        public rectangle(int side)
        {
            this.width = side;
            this.height = side;
        }

    }
}
