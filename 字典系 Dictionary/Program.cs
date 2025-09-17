using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 字典系_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region HW-TwoSum 
            ////Hw1: TwoSum => 只能跑一個迴圈(需要使用dictionary)
            //int[] inputs = { 3, 2, 4 };
            //int target = 6;

            //Dictionary<int, int> dicts = new Dictionary<int, int>();
            //for (int i = 0; i < inputs.Length; i++)
            //{
            //    if (!dicts.ContainsKey(inputs[i]))
            //        dicts.Add(target - inputs[i], i);
            //    else
            //        Console.WriteLine(dicts[inputs[i]].ToString() + i);
            //}

            #endregion

            #region HW-MaxProfit 
            ////Hw2: MaxProfit => 只能跑一個迴圈

            //int[] prices = { 7, 6, 4, 3, 1 };
            //int x = prices[0];
            //int MaxP = 0;
            //for (int i = 0; i < prices.Length; i++)
            //{
            //    if (prices[i] < x)
            //        x = prices[i];
            //    int y = prices[i];
            //    if (y - x > MaxP)
            //        MaxP = y - x;
            //    if (MaxP < 0)
            //        MaxP = 0;
            //}
            //Console.WriteLine(MaxP);

            #endregion

            #region HW-滑塊
            ////Hw3: 給定一個陣列: [100, 200, 300, 400]  以及任意滑塊數字中，找出最大數字
            //int[] ints = { 100, 200, 300, 400 };
            //int slide = 2;
            //int subInt = 0;

            //for (int j = 0; j < slide; j++)
            //{
            //    subInt += ints[j];
            //}
            //int MaxInt = subInt;

            //for (int i = 0; i < ints.Length - slide; i++)
            //{
            //    subInt = subInt - ints[i] + ints[i + slide];
            //    if (MaxInt < subInt)
            //        MaxInt = subInt;
            //}

            //Console.WriteLine(MaxInt);

            #endregion

            #region HW-Longest Substring Without Repeating Characters
            ////HW4: 給定任意的字串，找出該字串中不重複的最大長度字串 (提示滑塊)
            //// https://leetcode.com/problems/longest-substring-without-repeating-characters/description/

            //string s = "pwwkew";
            //string LongString = "";
            //int MaxStringCount = 0;
            //for (int i = 0; i < s.Length; i++)
            //{
            //    int slide = 0;
            //    string subString = "";
            //    for (int j = i; j < s.Length - slide + 1; j++)
            //    {
            //        if (!subString.Contains(s[j]))
            //        {
            //            subString += s[j];
            //            slide++;
            //            if (slide > MaxStringCount)
            //            {
            //                MaxStringCount = slide;
            //                LongString = subString;
            //            }
            //        }
            //        else
            //            break;
            //    }
            //}
            //Console.WriteLine(MaxStringCount);
            //Console.WriteLine(LongString);
            #endregion

            // FindLongestNonRepeatString

            #region HW-Longest Substring Without Repeating Characters V1
            //string s = "pwwkew";
            //string LongString = "";
            //int MaxStringCount = 0;
            //string subString = "";
            //int slide = 0;
            //for (int i = 0; i < s.Length; i++)
            //{
            //    if (subString.Contains(s[i]))
            //    {
            //        subString = "";
            //        slide = 0;
            //    }

            //    if (!subString.Contains(s[i]))
            //    {
            //        slide++;
            //        subString += s[i];
            //        if (slide > MaxStringCount)
            //        {
            //            MaxStringCount = slide;
            //            LongString = subString;
            //        }
            //    }

            //}
            //Console.WriteLine(MaxStringCount);
            //Console.WriteLine(LongString);

            #endregion


            #region HW-Longest Substring Without Repeating Characters V2
            string s = "pwwkew";
            string subStr = "";
            int count = 0;
            int Maxsub = 0;
            string MaxStr = "";
            while (true)
            {
                subStr = CheckIsSameChar(s);
                count = s.IndexOf(subStr) + subStr.Length;
                s = s.Substring(count);
                if (subStr.Length > Maxsub)
                {
                    Maxsub = subStr.Length;
                    MaxStr = subStr;
                }
                if (s.Length == 0)
                    break;
            }

            Console.WriteLine(Maxsub);
            Console.WriteLine(MaxStr);


            #endregion




            Console.ReadKey();
        }





        static Dictionary<int, int> InputWords(int[] input, int target)
        {
            Dictionary<int, int> dicts = new Dictionary<int, int>();
            for (int i = 0; i < input.Length; i++)
            {
                if (!dicts.ContainsKey(target - input[i]))
                    dicts.Add(target - input[i], input[i]);
                else
                {
                    break;
                }
            }
            return dicts;
        }

        static bool SameChar(string s, string subString)
        {
            HashSet<String> set = new HashSet<String>();
            bool sameChar = true;

            for (int i = 0; i < subString.Length; i++)
            {
                if (sameChar)
                    sameChar = set.Add(subString[i].ToString());
            }
            sameChar = set.Add(s);
            return sameChar;

        }
        static string CheckIsSameChar(string s)
        {
            string sub = "";
            for (int i = 0; i < s.Length; i++)
            {
                bool same = SameChar(s[i].ToString(), sub);
                if (same)
                {
                    sub += s[i].ToString();
                }
                else
                {
                    break;
                }
            }
            return sub;
        }



    }
}
