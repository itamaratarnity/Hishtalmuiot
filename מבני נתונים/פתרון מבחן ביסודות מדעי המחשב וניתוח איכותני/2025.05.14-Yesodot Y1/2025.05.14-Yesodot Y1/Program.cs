using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace _2025._05._14_Yesodot_Y1
{
    internal class Program
    {
        static string Print(int[] arr)
        {
            string result = "";
            for (int i = 0; i < arr.Length; i++)
                result += arr[i] + " ";

            return result;
        }

        static string Print(Bottle[] arr)
        {
            string result = "";
            for (int i = 0; i < arr.Length; i++)
            {
                Bottle b = arr[i];
                result += $"Bottle {i}: \n"
                    + $"currentAmount: {b.GetCurrentAmount()} \n"
                    + $"capacity: {b.GetCapacity()} \n"
                    + $"isOpen: {b.IsOpen()} \n"
                    + $"------------------\n";

            }

            return result;
        }

        static void Q1(int[] arr)
        {
            int count = 0;
            Console.WriteLine("i \t num \t digit \t count \t arr[i] \t arr ");
            Console.WriteLine("----------------------------------------------------------------------");
            for (int i = 0; i < arr.Length; i++)
            {
                int num = arr[i] / 10;
                int digit = num % 10;
                if (digit == i)
                    count++;

                Console.WriteLine($"{i} \t {num} \t {digit} \t {count} \t {arr[i]} \t {Print(arr)}");
            }
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"count: {count}");
        }

        static int[] Q2(int[] arr)
        {
            int totalPos = 0;
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] >= 0)
                    totalPos++;

            int[] pos = new int[totalPos];
            int index = 0;
            for (int i = 0; i < arr.Length; i++)
                if (arr[i] > 0)
                {
                    pos[index] = arr[i];
                    index++;
                }

            return pos;
        }

        static void Main(string[] args)
        {
            //int[] arr = { 30, 141, 324, 623, 8004, 458, 6 };
            //Q1(arr);

            //int[] arr0 = { 110, 120, 130, 140, 150, 160, 170 };
            //Q1(arr0);

            //int[] arr4 = { 100, 110, 120, 130, 200, 300, 400 };
            //Q1(arr4);

            //int[] arrPosNeg = { 9, -1, 6, 12, -3, 8, 7, 20, -5, 9, 0 };
            //Console.WriteLine("positive and negatives:\t" + Print(arrPosNeg));
            //int[] posOnly = Q2(arrPosNeg);
            //Console.WriteLine("only positives: \t" + Print(posOnly));

            int[] arr = { 24, 174, 283, 391};
            Q1(arr);

            //Bottle[] bottles = new Bottle[3]
            //{
            //    new Bottle(0.5, 1, true),
            //    new Bottle(0.3, 0.5, false),
            //    new Bottle(0.8, 1, true)
            //};
            //Console.WriteLine(Print(bottles));
            //Console.WriteLine($"bottle 1 has more amount than bottle 2: {HasMoreAmount(bottles[0], bottles[1])}");
            //Console.WriteLine($"bottle 1 has more amount than bottle 3: {HasMoreAmount(bottles[0], bottles[2])}");
            //Console.WriteLine($"bottle 2 has more amount than bottle 3: {HasMoreAmount(bottles[1], bottles[2])}");
            //Console.WriteLine($"number of open bottles: {HowManyOpens(bottles)}");

        }

        static bool HasMoreAmount(Bottle b1, Bottle b2)
        {
            return b1.GetCurrentAmount() > b2.GetCurrentAmount();
        }

        static int HowManyOpens(Bottle[] bottles)
        {
            int count = 0;
            for (int i = 0; i < bottles.Length; i++)
                if (bottles[i].IsOpen())
                    count++;
            return count;
        }
    }
}
