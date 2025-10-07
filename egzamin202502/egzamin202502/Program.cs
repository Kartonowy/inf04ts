using System.Runtime;
using System.Runtime.CompilerServices;

namespace egzamin202502
{
    internal class Program
    {
        static int[] occurance = new int[49];

        static void Main(string[] args)
        {
            Console.WriteLine("Ile wygenerować losowań?");
            int nOfSets = int.Parse(Console.ReadLine()!);


            Console.WriteLine("Zestawy wygenerowanych liczb:");

            int[][] res = fillRes(nOfSets);

            printRes(res, nOfSets);

            printOccurance();

        }

        static int[][] fillRes(int nOfSets)
        {
            Random rand = new Random();
            int[][] results = new int[nOfSets][];

            for (int j = 0; j < nOfSets; j++)
            {
                results[j] = new int[6];

                for (int i = 0; i < 6; i++)
                {
                    int  rolled_number = rand.Next() % 50; ;
                    results[j][i] = rolled_number;
                    occurance[rolled_number - 1] += 1;
                }
            }

            return results;
        }

        static void printRes(int[][] res, int length) {
            for (int j = 0; j < length; j++)
            {
                Console.Write($"Losowanie {j + 1}: ");
                for (int i = 0; i < 6; i++)
                {
                    Console.Write($"{res[j][i]} ");
                }
                Console.WriteLine();
            }
        }   
        static void printOccurance() {
            for (int j = 0; j < 49; j++)
            {
                Console.WriteLine($"Wystąpienia liczby {j + 1}: {occurance[j]}");
            }
        }   

    }
}
