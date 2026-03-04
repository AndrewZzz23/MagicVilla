using System;
using System.Timers;

namespace curso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            Console.WriteLine("1. suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. multiplicación");
            Console.WriteLine("4. division");

            Console.WriteLine("escoje una opcion");
            opcion = Convert.ToInt32(Console.ReadLine());

            if (opcion == 1)
            {
                Suma();
            }
            if (opcion == 2)
            {
                float resultado = 0;

                resultado = Resta();
                Console.WriteLine(resultado);

            }
            if (opcion == 3)
            {
                float n1 = 0;
                float n2 = 0;
                Console.WriteLine("ingresre primer numero");
                n1= Convert.ToSingle(Console.ReadLine());

                Console.WriteLine("ingresre segundo numero");
                n2 = Convert.ToSingle(Console.ReadLine());

                Mult(n1,n2);
            }

            if (opcion == 4)
            {
                float n1, n2;
                float resultado = 0.0f;

                Console.WriteLine("ingresre primer numero");
                n1 = Convert.ToSingle(Console.ReadLine());

                Console.WriteLine("ingresre segundo numero");
                n2 = Convert.ToSingle(Console.ReadLine());

                resultado = division(n1, n2);

                Console.WriteLine("el resultado es {0}", resultado);
            }


            Console.ReadKey();
        }


        static void Suma()
        {
            float a, b;
            float r = 0;

            Console.WriteLine("ingrese primer numero");
            a = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("ingrese Segundo numero");
            b = Convert.ToSingle(Console.ReadLine());

            r = a + b;

            Console.WriteLine("resultado es: {0}", r);
        }

        static float Resta()
        {
            float a, b;
            float r = 0;

            Console.WriteLine("ingrese primer numero");
            a = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("ingrese Segundo numero");
            b = Convert.ToSingle(Console.ReadLine());

            r = a + b;

            return r;
        }
        static void Mult(float a  , float b)
        {
            float r;
            r = a * b;
            Console.WriteLine("el resultado es {0}", r);
        }

        static float division(float a, float b)
        {
            float r = 0;

            if (b == 0)
            {
                Console.WriteLine("No es podible dividir entre cero");
                    return 0.0f;
            }
            else
            {
                r = a / b;
                return r;
            }
        }
    }
}
