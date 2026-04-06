using System;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== MENU DE EXERCÍCIOS =====");
            Console.WriteLine("1 - Tabuada");
            Console.WriteLine("2 - Números Pares");
            Console.WriteLine("3 - Contagem Regressiva");
            Console.WriteLine("4 - Soma de Intervalo");
            Console.WriteLine("5 - Fatorial");
            Console.WriteLine("6 - Média de Notas");
            Console.WriteLine("7 - Potenciação");
            Console.WriteLine("8 - Escada de Asteriscos");
            Console.WriteLine("9 - Número Primo");
            Console.WriteLine("10 - Fibonacci");
            Console.WriteLine("11 - Múltiplos de 3 e 5");
            Console.WriteLine("12 - Lista de Nomes");
            Console.WriteLine("13 - Soma de Array");
            Console.WriteLine("14 - Maior Valor");
            Console.WriteLine("15 - Contar letra A");
            Console.WriteLine("16 - Filtrar Negativos");
            Console.WriteLine("17 - Inverter Texto");
            Console.WriteLine("18 - Aumento de Preços");
            Console.WriteLine("19 - Verificar Fruta");
            Console.WriteLine("20 - Pares e Ímpares");
            Console.WriteLine("==============================");

            Console.Write("Escolha um exercício: ");
            int opcao = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcao)
            {
                case 1: Ex1.Executar(); break;
                case 2: Ex2.Executar(); break;
                case 3: Ex3.Executar(); break;
                case 4: Ex4.Executar(); break;
                case 5: Ex5.Executar(); break;
                case 6: Ex6.Executar(); break;
                case 7: Ex7.Executar(); break;
                case 8: Ex8.Executar(); break;
                case 9: Ex9.Executar(); break;
                case 10: Ex10.Executar(); break;
                case 11: Ex11.Executar(); break;
                case 12: Ex12.Executar(); break;
                case 13: Ex13.Executar(); break;
                case 14: Ex14.Executar(); break;
                case 15: Ex15.Executar(); break;
                case 16: Ex16.Executar(); break;
                case 17: Ex17.Executar(); break;
                case 18: Ex18.Executar(); break;
                case 19: Ex19.Executar(); break;
                case 20: Ex20.Executar(); break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}