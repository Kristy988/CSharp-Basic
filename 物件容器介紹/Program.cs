using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 物件容器介紹
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            #region Stack 
            ////Stack<int> stack = new Stack<int>();
            ////stack.Push(10);
            ////stack.Push(20);
            ////stack.Push(30);

            ////Console.WriteLine(stack.Pop());
            ////Console.WriteLine(stack.Pop());
            ////Console.WriteLine(stack.Pop());

            #endregion

            #region 前序
            //string input = "-+2*319";
            //Stack<int> stack = new Stack<int>();
            //for (int i = input.Length - 1; i >= 0; i--)
            //{

            //    if (int.TryParse(input[i].ToString(), out int num1))
            //    {
            //        stack.Push(num1);
            //    }
            //    else
            //    {
            //        if (input[i].ToString() == "+")
            //            stack.Push(stack.Pop() + stack.Pop());
            //        if (input[i].ToString() == "-")
            //            stack.Push(stack.Pop() - stack.Pop());
            //        if (input[i].ToString() == "*")
            //            stack.Push(stack.Pop() * stack.Pop());
            //        if (input[i].ToString() == "/")
            //            stack.Push(stack.Pop() / stack.Pop());
            //    }
            //}
            //Console.WriteLine(stack.Pop());

            #endregion

            #region HW-後序運算
            //string input = "231*+9-";
            //Stack<int> stack = new Stack<int>();

            //for (int i = 0; i < input.Length; i++)
            //{
            //    int x = 0;
            //    int y = 0;
            //    if (int.TryParse(input[i].ToString(), out int num1))
            //        stack.Push(num1);

            //    else
            //    {
            //        if (input[i].ToString() == "+")
            //        {
            //            x = stack.Pop();
            //            y = stack.Pop();
            //            stack.Push(y + x);
            //        }
            //        if (input[i].ToString() == "-")
            //        {
            //            x = stack.Pop();
            //            y = stack.Pop();
            //            stack.Push(y - x);
            //        }
            //        if (input[i].ToString() == "*")
            //        {
            //            x = stack.Pop();
            //            y = stack.Pop();
            //            stack.Push(y * x);
            //        }
            //        if (input[i].ToString() == "/")
            //        {
            //            x = stack.Pop();
            //            y = stack.Pop();
            //            stack.Push(y / x);
            //        }
            //    }
            //}
            //Console.WriteLine(stack.Pop());

            #endregion

            #region HW-中序轉後序
            //// 中序:2+3*1-9 -->231*+9-

            //string s = "1+2-5";  //12+5-
            //string symbol = "";
            //int s_count = 0;
            //string num = "";
            //Stack<string> stack = new Stack<string>();
            //for (int i = s.Length - 1; i >= 0; i--)
            //{
            //    if (s[i].ToString() == "-" || s[i].ToString() == "+")
            //    {
            //        symbol += s[i].ToString();
            //        //Console.WriteLine(s[i]);
            //        //Console.WriteLine(symbol);
            //        s_count++;
            //    }
            //    if (int.TryParse(s[i].ToString(), out int n2))
            //    {
            //        num += s[i].ToString();

            //    }
            //    if (s_count == 1)
            //    {
            //        stack.Push(symbol);
            //        stack.Push(num);
            //        symbol = "";
            //        num = "";
            //        s_count = 0;
            //    }
            //    if (i == 0)
            //    {
            //        stack.Push(s[0].ToString());
            //    }
            //}
            //Console.WriteLine(stack.Pop() + stack.Pop() + stack.Pop() + stack.Pop() + stack.Pop());


            #endregion

            #region 中序轉後序 核心功能
            ////共同點 => 核心功能
            ////1.遇到數字先出數字
            ////2.遇到符號先儲存Stack
            ////3.末尾輸出符號


            //string s = "2+3";
            //Stack<string> stack = new Stack<string>();
            //string result = "";
            //for (int i = 0; i < s.Length; i++)
            //{
            //    if (int.TryParse(s[i].ToString(), out int n))
            //    {
            //        result += n.ToString();
            //    }
            //    else
            //    {
            //        stack.Push(s[i].ToString());

            //    }
            //    if (i == s.Length - 1)
            //    {
            //        result += stack.Pop();
            //    }
            //}
            //Console.WriteLine(result);

            #endregion

            #region 中序轉後序 附加功能
            string s = "2+3*5-9";
            Stack<string> stack = new Stack<string>();
            string result = "";
            string lastoper = "";
            for (int i = 0; i < s.Length; i++)
            {
                if (Char.IsDigit(s[i]))
                {
                    result += s[i];
                    continue;
                }
                bool checkPiority = CheckPiority(s[i].ToString(), lastoper);
                if (!checkPiority)
                {
                    stack.Push(s[i].ToString());
                    lastoper = s[i].ToString();
                }
                else
                {
                    while (stack.Count > 0)
                    {
                        result += stack.Pop();
                    }
                    stack.Push(s[i].ToString());
                }
            }
            while (stack.Count > 0)
            {
                result += stack.Pop();
            }
            Console.WriteLine(result);

            #endregion



            Console.ReadKey();
        }
        /// <summary>
        /// 檢視符號的優先權
        /// </summary>
        /// <param name="s">後面的符號</param>
        /// <param name="lastoper">前面的符號</param>
        /// <returns><c>true</c>前面符號優先權大 輸出符號 <c>false </c>後面符號優先權大 儲存符號 </returns>
        static bool CheckPiority(string s, string lastoper)
        {
            int A = GetPiority(lastoper);
            int B = GetPiority(s);

            if (A >= B)
                return true; //result

            else
                return false; //stack

        }

        static int GetPiority(string lastoper)
        {
            if (lastoper == "+" || lastoper == "-")
                return 1;
            if (lastoper == "*" || lastoper == "/")
                return 2;
            else
                return 0;
        }

    }
}
