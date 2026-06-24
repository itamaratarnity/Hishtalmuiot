using System;

namespace NodeMyStructure
{
    public class Program
    {
        /// <summary>
        /// לא נרשם אם אסור להשתמש במבנה עזר אחר ממה שיש
        /// </summary>
        /// <param name="myStructure"></param>
        /// <returns></returns>
        public static int Count(MyStructure<int> struct1)
        {
            MyStructure<int> temp = new MyStructure<int>();
            int count = 0;
            if (struct1.IsEmpty())
            {
                return count;
            }

            while (!struct1.IsEmpty())
            {
                int num2 = struct1.Pop();
                temp.Push(num2);
                count++;
            }

            while (!temp.IsEmpty())
            {
                struct1.Push(temp.Pop());
            }

            return count;
        }

        /// <summary>
        /// פעולת עזר: מביא אלמנט
        /// </summary>
        /// <param name="struct1"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static int GetElementByIndex(MyStructure<int> struct1, int index)
        {
            MyStructure<int> temp = new MyStructure<int>();
            int i = 0;
            int num = 0;
            if (struct1.IsEmpty())
            {
                return -1;
            }

            while (!struct1.IsEmpty())
            {
                int num2 = struct1.Pop();
                temp.Push(num2);
                if (i == index)
                    num = num2;
                i++;
            }

            while (!temp.IsEmpty())
            {
                struct1.Push(temp.Pop());
            }
            return num;
        }
        /// <summary>
        /// לא נרשם אם אסור להשתמש במבנה עזר אחר ממה שיש
        /// </summary>
        /// <param name="myStructure"></param>
        /// <returns></returns>
        public static MyStructure<int> Reverse(MyStructure<int> struct1)
        {
            MyStructure<int> result = new MyStructure<int>();
            int total = Count(struct1);
            for (int i = 0; i < total; i++)
            {
                int num = GetElementByIndex(struct1, i);
                result.Push(num);
            }

            return result;
        }

        /// <summary>
        /// AI Solution
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="s"></param>
        /// <returns></returns>
        public static MyStructure<T> Reverse2<T>(MyStructure<T> s)
        {
            MyStructure<T> temp = new MyStructure<T>();
            MyStructure<T> reversed = new MyStructure<T>();

            // Move from original to temp
            while (!s.IsEmpty())
            {
                temp.Push(s.Pop());
            }

            // Restore original and build reversed
            while (!temp.IsEmpty())
            {
                T x = temp.Pop();
                s.Push(x);         // restore original
                reversed.Push(x); // build reversed copy
            }

            return reversed;
        }

        /// <summary>
        /// IsExists
        /// יש לשמור על סדר המבנה בגלל שלאחר מכן צריך להפוך
        /// </summary>
        /// <param name="struct"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public static bool IsExists(MyStructure<int> struct1, int num1)
        {
            MyStructure<int> temp = new MyStructure<int>();
            bool found = false;
            if (struct1.IsEmpty())
            {
                return found;
            }

            while (!struct1.IsEmpty())
            {
                int num2 = struct1.Pop();
                temp.Push(num2);
                if (num1 == num2)
                    found = true;
            }

            while (!temp.IsEmpty())
            {
                struct1.Push(temp.Pop());
            }

            return found;
        }

        /// <summary>
        /// Main:
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            MyStructure<int> struct1 = new MyStructure<int>();
            Console.WriteLine("Enter a number (or -999 to exit):");
            int num = int.Parse(Console.ReadLine());
            while (num != -999)
            {
                struct1.Push(num);
                Console.WriteLine("Enter a number (or -999 to exit):");
                num = int.Parse(Console.ReadLine());
            }
            if (!struct1.IsEmpty())
            {
                Console.WriteLine(struct1);
            }
            else
            {
                Console.WriteLine("Empty Structure");
            }

            Console.WriteLine("Enter a number to search in the stucture");
            num = int.Parse(Console.ReadLine());
            bool found = IsExists(struct1, num);
            if (found)
            {
                Console.WriteLine($"{num} found in {struct1}");
            }
            else
            {
                Console.WriteLine($"{num} not found in {struct1}");
            }

            MyStructure<int> newOne = Reverse(struct1);
            Console.WriteLine(newOne);
            Console.WriteLine(struct1);

            MyStructure<int> newOne2 = Reverse2(struct1);
            Console.WriteLine(newOne);
            Console.WriteLine(struct1);
        }
    }
}
