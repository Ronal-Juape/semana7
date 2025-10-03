using System;

using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;

using System.Text;
using System.Threading;
using System.Threading.Tasks;



namespace ConsoleApp1

{

    internal class Program

    {

        static void Main(string[] args)

        { 

            Random XD = new Random();

            int numero = XD.Next(10);//genera numero aleatorio = 7

            int numeroadivinado;

            do

            {

                Console.WriteLine("Ingrese el n°: ");

                numeroadivinado = int.Parse(Console.ReadLine());//numero adivinado = 7

                if (numeroadivinado == numero) //adivinastes


                {
                    for (int i = 0; i < 6; i++)
                    {


                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinastes!");
                        Console.ResetColor();
                        Thread.Sleep(500);//pause 1/2 segundo
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinastes!");
                        Console.ResetColor();
                        Thread.Sleep(500);//pause 1/2 segundo
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.Blue;
                        Console.Beep(1000, 500);
                        Console.WriteLine("adivinastes!");
                        Console.ResetColor();
                        Thread.Sleep(500);//pause 1/2 segundo
                        Console.Clear();
                    }
                }
                else
                { //aleatorio=5 Numeroadivinado=8
                  //5<8 el aleatorio es menor
                  if (numero<numeroadivinado)
                    {
                        Console.WriteLine("el aleatorio es menor");
                  }
                    else
                    {
                        Console.WriteLine("El numero mayor");
                    }



                }



            }

            while (numeroadivinado!=numero);//7!=7 (false)

        }

    }

}
