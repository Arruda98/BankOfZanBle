using System;
using System.Security.Cryptography.X509Certificates;

namespace Prata
{
    class Banco
    {
        static double saldo = 0;

        public static void Main(string[] args)
        {
            Menu();
        }

        public static void Menu()
        {
            Console.Clear();

            Console.WriteLine("====== Bank of ZanBle ======");
            Console.WriteLine("O que você deseja fazer?");
            Console.WriteLine("1 - Depositar");
            Console.WriteLine("2 - Sacar");
            Console.WriteLine("3 - Consultar saldo");
            Console.WriteLine("4 - Sair");

            int resposta = int.Parse(Console.ReadLine());

            switch (resposta)
            {
                case 1: Depositar(); break;
                case 2: Sacar(); break;
                case 3: ConsultarSaldo(); break;
                case 4: Sair(); break;
                default:
                    break;
            }
        }

        public static void Depositar()
        {
            Console.Clear();

            Console.WriteLine("Qual valor você deseja depositar?");
            double deposito = double.Parse(Console.ReadLine());

            saldo = saldo + deposito;

            Console.WriteLine("Deposito concluído com sucesso!");
            Console.WriteLine($"Novo saldo: R$ {saldo}");
            Thread.Sleep(2500);

            Menu();
        }

        public static void Sacar()
        {
            Console.Clear();

            Console.WriteLine("Quanto você deseja sacar?");
            double saque = double.Parse(Console.ReadLine());

            saldo = saldo - saque;

            Console.WriteLine($"Novo saldo: R$ {saldo}");
            Thread.Sleep(2500);

            Menu();
        }

        public static void ConsultarSaldo()
        {
            Console.Clear();

            Console.WriteLine($"Seu saldo atual é de: R$ {saldo}");
            Thread.Sleep(2500);

            Menu();
        }

        public static void Sair()
        {
            Console.Clear();

            Console.WriteLine("====== Bank of ZanBle ======");

            Console.WriteLine("Agradecemos a confiança no maior dos bancos dos Pratas!\nAté a próxima, Prata!!!");


        }
    }
}