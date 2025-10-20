using System;

namespace OOPRAKTIK
{
    public class Circle
    {
        private double radius;

        public double Radius
        {
            get { return radius; }
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
                else
                {
                    Console.WriteLine("Радиус должен быть больше 0!");
                    radius = 1;
                }
            }
        }

        public Circle(double circleRadius)
        {
            Radius = circleRadius;
        }

        public void GetArea()
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"Площадь круга: {area}.");
        }
    }
}
