using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Rectangle
    {
        public double Height;
        public double Width;

        public void Show()
        {
            Console.WriteLine($"Прямоугольник:");
            Console.WriteLine($"Высота:{Height}");
            Console.WriteLine($"Ширина:{Width}");
        }
        public double Perimetr()
        {
            return 2 * Height + 2 * Width;

        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Rectangle rect = new Rectangle();
            rect.Height = 2;
            rect.Width = 3;
            rect.Show();
            double Perimetr = rect.Perimetr();
            Console.WriteLine($"Периметр прямоугольника: {Perimetr}");
            Console.ReadKey();
            
        }
    }
}
