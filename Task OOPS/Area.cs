using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_OOPS
{
    public interface Shape
    {
        public double GetArea();

    }

    //circle area
    public class Circle : Shape
    {
        public double radius;
        public Circle(double r)
        {
            radius = r;


        }
        public double GetArea()
        {
            return Math.PI * radius * radius;
        }

    }

    //reactangle area

    public class Rectangle : Shape
    {

        public double hight;
        public double width;
        public  Rectangle(double w,double h)
        {
            width = w;
            hight = h;

        }
        public double GetArea()
        {
            return width * hight;

        }
    }

    //square area

    public class Square:Shape
    {

        public double side;

        public Square(double s)
        {
            side = s;
        }

        public double GetArea()
        {
            return side * side;
        }

    }


   
}
