using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int a, b;
            Console.WriteLine("nhập a là:     ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("nhập b là:     ");
            b = int.Parse(Console.ReadLine());

            int s = a * b;
            int p = (a + b) * 2;

            Console.WriteLine($"diện tích hình chữ nhật là:   {s}");
            Console.WriteLine($"chu vi hình chữ nhật là:      {p}");
            Console.ReadKey();


        
        
        
        
        }

    }
}
