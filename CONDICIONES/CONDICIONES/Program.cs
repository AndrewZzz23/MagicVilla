using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CONDICIONES
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double factura;

            Console.WriteLine("ingrese el valor de factura:");
            factura = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Es vip?, 1=si 0=no:");

            int vip = Convert.ToInt32(Console.ReadLine());

            if (vip != 1 && vip != 0) 
            {
              if (vip = 1)
                {

                }
            }
            
        }
    }
}
