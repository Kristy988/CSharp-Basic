using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 遞迴練習
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int total = GetTotal(5);
            //Console.WriteLine(total);
            // T(0) = 0
            // 10+T(9)
            // 10+9+T(8)
            // 10+9+8+T(7)
            // 10+9+8+7+T(6)
            // 10+9+8+7+6+T(5)
            // 10+9+8+7+6+5+T(4)
            // 10+9+8+7+6+5+4+T(3)
            // 10+9+8+7+6+5+4+3+T(2)
            // 10+9+8+7+6+5+4+3+2+T(1)
            // 10+9+8+7+6+5+4+3+2+1+T(0)

            // 1, 1, 2, 3, 5, 8, 13, 21, 34, 55
            //Console.WriteLine(GetNum(6));

            #region 遞迴練習題
            //給定任何n個不重複的字元，並找出所有的排列組合
            //例如：  輸入 a, b, c
            //輸出：
            //abc
            //acb
            //bac
            //bca
            //cba
            //cab
            //string x = "abc";

            //可用可不用迴圈

            string input = "abc";
            List<string> permutations = GetPermutations(input);

            foreach (string permutation in permutations)
            {
                Console.WriteLine(permutation);
            }
            #endregion

            Console.ReadKey();
        }

        static List<string> GetPermutations(string input)
        {
            List<string> results = new List<string>();
            Permute(input, "", results);
            return results;
        }

        static void Permute(string input, string current, List<string> results)
        {
            if (input.Length == 0)
            {
                results.Add(current);
            }
            else
            {
                for (int i = 0; i < input.Length; i++)
                {
                    string newInput = input.Substring(0, i) + input.Substring(i + 1);
                    Permute(newInput, current + input[i], results);
                }
            }
        }


        static int GetTotal(int num)
        {
            if (num == 1)
                return 1;
            return num * GetTotal(num - 1);
        }

        static int GetNum(int num)
        {
            if (num == 1 || num == 2)
                return 1;
            return GetNum(num - 1) + GetNum(num - 2);
        }

        //static string GetString(string str)
        //{


        //    //return
        //}
    }
}
