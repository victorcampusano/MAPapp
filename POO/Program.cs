using System;

namespace POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Automovil carro = new Automovil(null);

            //carro.encender();

            carro.acelerar(100, 60);


            Console.WriteLine(carro.getKilometroRecorridos());

        }
    }
}