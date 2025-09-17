using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 排序演算法
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 氣泡排序
            //int[] numbers = { 76, 47, 33, 13, 15, 66, 22, 39, 13, 3 };
            //bool swap = true;
            //for (int i = 0; i < numbers.Length - 1 && swap; i++)
            //{
            //    swap = false;
            //    for (int j = 0; j < numbers.Length - i - 1; j++)
            //    {
            //        if (numbers[j + 1] < numbers[j])
            //        {
            //            int n = numbers[j + 1];
            //            numbers[j + 1] = numbers[j];
            //            numbers[j] = n;
            //            swap = true;
            //        }
            //    }
            //}

            //foreach (var i in numbers)
            //{
            //    Console.Write(i + "   ");
            //}
            #endregion

            #region 二分搜尋法
            //int target = 15;
            //int min = 0;
            //int max = numbers.Length - 1;


            //while (true)
            //{
            //    int cut = (min + max) / 2;
            //    if (numbers[cut] < target)
            //    {
            //        min = cut;
            //        continue;
            //    }


            //    if (numbers[cut] > target)
            //    {
            //        max = cut;
            //        continue;
            //    }

            //    if (numbers[cut] == target)
            //    {
            //        Console.Write(cut);
            //        break;
            //    }

            //}





            #endregion

            #region 快速排序第一關
            int[] numbers = { 66, 30, 69, 67, 62, 47, 68, 32, 64, 79 };
            int m = numbers[0];
            int j = numbers.Length - 1;
            int i = 0;
            //while (i != j)
            //{

            //    while (numbers[j] > m && i != j)
            //    {
            //        j--;
            //    }

            //    if (numbers[j] < m)
            //    {
            //        (numbers[i], numbers[j]) = (numbers[j], numbers[i]);
            //        i++;
            //    }

            //    while (numbers[i] < m && i != j)
            //    {
            //        i++;
            //    }

            //    if (numbers[i] > m)
            //    {
            //        (numbers[i], numbers[j]) = (numbers[j], numbers[i]);
            //        j--;
            //    }

            //}
            int[] ints = GetNumbers(numbers, 0, numbers.Length - 1);
            foreach (int x in ints)
            {
                Console.Write(x + " ");
            }


            #endregion

            Console.ReadKey();
        }

        static int[] GetNumbers(int[] numbers, int start, int end)
        {
            int m = numbers[start];
            int j = end;
            int i = start;
            while (i != j)
            {

                while (numbers[j] >= m && i != j)
                {
                    j--;
                }

                //if (numbers[j] < m)
                //{
                (numbers[i], numbers[j]) = (numbers[j], numbers[i]);

                //}

                while (numbers[i] <= m && i != j)
                {
                    i++;
                }

                //if (numbers[i] > m)
                //{
                (numbers[i], numbers[j]) = (numbers[j], numbers[i]);

                //}
            }



            if (i > start)
            {
                GetNumbers(numbers, start, i - 1);
            }

            if (j < end)
            {
                GetNumbers(numbers, j + 1, end);
            }

            return numbers;
        }
    }
}
