using System;

namespace calduladora_de_costo
{
    class program
    {
        static void Main(string[] args)
        {
            double p1=0, p2=0, p3 = 0, cant1=0, cant2=0, cant3, sub1, sub2, sub3, subTt;
            Console.WriteLine("Inserte la cantidad y el precio del producto 1");
         
            cant1=double.Parse(Console.ReadLine());
            p1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Inserte la cantidad y el precio del producto 2");

            cant2 = double.Parse(Console.ReadLine());
            p2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Inserte la cantidad y el precio del producto 3");

            cant3 = double.Parse(Console.ReadLine());
            p3 = double.Parse(Console.ReadLine());
            sub1 = cant1 * p1; 
            sub2 = cant2 * p2;
            sub3 = cant3 * p3;
            subTt = sub1 + sub2 + sub3;

            Console.WriteLine("Total del producto 1:" + sub1);
            Console.WriteLine("Total del producto 2:" + sub2);
            Console.WriteLine("Total del producto 3:" + sub3);
            Console.WriteLine("Total de los 3 productos:"+ subTt);

        }
    }

}
