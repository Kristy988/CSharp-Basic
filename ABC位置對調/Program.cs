using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABC位置對調
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 寫法一 
            //string input = "abc";
            //List<string> permutations = GetPermutations(input);

            //foreach (string permutation in permutations)
            //{
            //    Console.WriteLine(permutation);
            //}
            #endregion

            #region 寫法二
            char[] chars = { 'a', 'b', 'c' };
            List<string> permutations = new List<string>();
            GeneratePermutations(chars, 0, chars.Length - 1, permutations);

            foreach (var permutation in permutations)
            {
                Console.WriteLine(permutation);
            }
            #endregion

            //都先固定抓一個數
            //例如 abc 抓a
            //遞回跑 bc 跟 cb組合
            //再把a 放進去 就變成 abc acb

            //然後再抓b
            //遞回跑 ac跟 ca
            //再把b放進去 就變成 bac bca

            //string input = "abc";
            //List<string> result = new List<string>();
            //for (int i = 0; i < input.Length; i++)
            //{
            //    string dropString = input[i].ToString();
            //    string remainString = input.Remove(i, 1);
            //    result.Add(dropString + remainString);
            //    result.Add(dropString + SwapString(remainString));
            //}

            //foreach (string item in result)
            //{
            //    Console.WriteLine(item);
            //}
        }

        static string SwapString(string str)
        {
            char[] input = str.ToCharArray();
            (input[0], input[1]) = (input[1], input[0]);
            return new string(input);
        }


        #region 寫法一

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
        #endregion

        #region 寫法二
        static void GeneratePermutations(char[] chars, int left, int right, List<string> result)
        {
            if (left == right)
            {
                result.Add(new string(chars));
            }
            else
            {
                for (int i = left; i <= right; i++)
                {
                    Swap(ref chars[left], ref chars[i]);
                    GeneratePermutations(chars, left + 1, right, result);
                    Swap(ref chars[left], ref chars[i]); // backtrack
                }
            }
        }

        static void Swap(ref char a, ref char b)
        {
            (a, b) = (b, a);
        }
        #endregion
    }
}

