using CSharp基礎教學.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp基礎教學
{
    internal class Program
    {
        static void Main(string[] args) // 程式進入點
        {
            //int number = 10;
            //Console.WriteLine("Hello World");
            // 型別轉換
            // 字串轉任意型別 => 任意型別.Parse(<你要轉換的文字>)
            // 任意型別轉字串 => 變數.ToString()
            //string number1 = Console.ReadLine();
            //string number2 = Console.ReadLine();
            //int num1 = int.Parse(number1);
            //int num2 = int.Parse(number2);
            //int result = num1 + num2;
            //Console.WriteLine(result);
            //string result1 = result.ToString();

            //Console.WriteLine(result1);


            //int num1 = int.Parse(Console.ReadLine());
            //String input = Console.ReadLine();
            //if (int.TryParse(input))
            //{
            //    int result = int.Parse(input);
            //    String input2 = Console.ReadLine();
            //    if(int.TryParse(input2))
            //    {
            //        int result2 = int.Parse(input2); 
            //        int result3 = result + result2
            //    }
            //    else 
            //    { 
            //        Console.WriteLine("請輸入正確數值內容"); 
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("請輸入正確數值內容");
            //}


            //String input = Console.ReadLine(); 
            //int num1 = 0; //賦予num1定義
            //if (int.TryParse(input)) 
            //{
            //    num1 = int.Parse(input); //改寫num1值

            //}
            //else 
            //{
            //    Console.WriteLine("請輸入正確數值內容");
            //}

            //String input2 = Console.ReadLine();
            //int num2 = 0;
            //if (int.TryParse(input2)) 
            //{
            //    num2 = int.Parse(input2);
            //}
            //else
            //{
            //    Console.WriteLine("請輸入正確數值內容");
            //}


            Console.OutputEncoding = Encoding.UTF8;

            //String input1 = Console.ReadLine();
            //if (!int.TryParse(input1, out int num1))
            //{
            //    Console.WriteLine("請輸入正確數值內容");
            //}

            //String input2 = Console.ReadLine();
            //if (!int.TryParse(input2, out int num2))
            //{
            //    Console.WriteLine("請輸入正確數值內容");
            //}
            //Console.WriteLine(num1 + num2);

            //int.TryParse(Console.ReadLine(), out int num1);
            //int.TryParse(Console.ReadLine(), out int num2);
            //Console.WriteLine(num1 + num2);
            


            Console.ReadKey();

        }
    }
}
