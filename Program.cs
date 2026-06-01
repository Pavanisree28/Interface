using System;

namespace Interface
{
    interface Ishape
    {
        void Area();
        double perimeter();
    }

    class circle : Ishape
    {
        public double radius { get; set; }

        public void Area()
        {
            Console.WriteLine("Area of circle is : " +
                              (Math.PI * radius * radius));
        }

        public double perimeter()
        {
            return 2 * Math.PI * radius;
        }
    }

    class rectangle : Ishape
    {
        public double length { get; set; }
        public double breadth { get; set; }

        public void Area()
        {
            Console.WriteLine("Area of rectangle is : " +
                              (length * breadth));
        }

        public double perimeter()
        {
            return 2 * (length + breadth);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            circle c = new circle();
            c.radius = 5;
            c.Area();
            Console.WriteLine("Perimeter of circle is : " + c.perimeter());

            rectangle r = new rectangle();
            r.length = 10;
            r.breadth = 5;
            r.Area();
            Console.WriteLine("Perimeter of rectangle is : " + r.perimeter());
        }
    }
}