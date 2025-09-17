using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IF教學
{
    internal class IF
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            #region 轉型: Parse & TryParse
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
            //int num1 = 0;
            //if (int.TryParse(input)) 
            //{
            //    num1 = int.Parse(input);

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
            #endregion

            #region Tryparse 應用

            //Console.OutputEncoding = Encoding.UTF8;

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
            //Console.ReadKey();



            //int.TryParse(Console.ReadLine(), out int num1);
            //int.TryParse(Console.ReadLine(), out int num2);
            //Console.WriteLine(num1 + num2);
            #endregion

            #region IF作業

            //Console.OutputEncoding = Encoding.UTF8;
            //Console.WriteLine("請輸入披薩溫度:");
            //int.TryParse(Console.ReadLine(), out int Tempeture);
            //Console.WriteLine("請輸入披薩濕度:" + " %");
            //int.TryParse(Console.ReadLine(), out int moisture);
            //if (125 >= Tempeture && Tempeture >= 120 && 5 <= moisture && moisture <= 7)
            //{
            //    Console.WriteLine("好吃的披薩");

            //}
            //else
            //{
            //    Console.WriteLine("難吃的披薩");
            //}

            //Console.ReadKey();

            //Console.OutputEncoding = Encoding.UTF8;
            //Console.WriteLine("請輸入披薩溫度:");
            //int.TryParse(Console.ReadLine(), out int Tempeture);

            //if (125 < Tempeture && Tempeture < 120)
            //{
            //    Console.WriteLine("難吃的披薩");

            //}
            //else
            //{
            //    Console.WriteLine("請輸入披薩濕度:" + " %");
            //    int.TryParse(Console.ReadLine(), out int moisture);
            //    if (moisture > 5 && moisture < 7)
            //    {
            //        Console.WriteLine("好吃的披薩");
            //    }

            //    else { Console.WriteLine("難吃的披薩"); }

            //}

            #endregion

            #region 作業修正
            //Console.OutputEncoding = Encoding.UTF8;
            //Console.WriteLine("請輸入披薩溫度:");
            //if (!int.TryParse(Console.ReadLine(), out int Tempeture))
            //{
            //    Console.WriteLine("請輸入正確的數值");
            //    return;
            //}

            //if (Tempeture > 125 || Tempeture < 120)
            //{
            //    Console.WriteLine("難吃的披薩");
            //    return;
            //}

            //Console.WriteLine("請輸入披薩濕度:" + "  %");
            //if (!int.TryParse(Console.ReadLine(), out int moisture))
            //{
            //    Console.WriteLine("請輸入正確的數值");
            //    return;
            //}

            //if (moisture < 5 || moisture > 7)
            //{
            //    Console.WriteLine("難吃的披薩");
            //    return;
            //}

            //Console.WriteLine("好吃的披薩");
            #endregion

            #region 債務可否償還 :三元運算子
            // 三元運算子 => 當要執行判斷來決定賦予的內容時 (只適用於一行程式碼)//
            // 變數 =  (condition) ? 成立要賦予的內容  : 不成立要賦予的內容//
            // if(income>=500000)

            //Console.WriteLine("是否擁有房產?");
            //if (Console.ReadLine() == "Y")
            //{
            //    Console.WriteLine("可以償還");
            //    return;
            //}

            //Console.WriteLine("是否已婚?");
            //if (Console.ReadLine() == "Y")
            //{
            //    Console.WriteLine("可以償還");
            //    return;
            //}

            //Console.WriteLine("請問您的年收入?");
            //if (!int.TryParse(Console.ReadLine(), out int Income))
            //{
            //    Console.WriteLine("請輸入正確數值");
            //    return;
            //}

            ////if (Income < 10000)
            ////{
            ////    Income = Income * 10000;

            ////}

            //Income = (Income < 10000) ? Income * 10000 : Income;

            //if (Income >= 500000)
            //{
            //    Console.WriteLine("可以償還");
            //    return;
            //}

            //Console.WriteLine("無法償還");
            #endregion

            #region 作業-BMI
            //Console.WriteLine("BMI計算器");
            //Console.WriteLine("請輸入體重:");
            //if (!double.TryParse(Console.ReadLine(), out double Weight))
            //{
            //    Console.WriteLine("請輸入正確數值");
            //    return;
            //}

            //Console.WriteLine("請輸入身高:");
            //if (!double.TryParse(Console.ReadLine(), out double Height))
            //{
            //    Console.WriteLine("請輸入正確數值");
            //    return;
            //}

            //Height = (Height < 3) ? Height : Height/100 ;
            //double BMI = Weight / (Height * Height);

            //if (BMI < 18.5)
            //{
            //    Console.WriteLine("過瘦");
            //    Console.WriteLine("BMI值: " + BMI);
            //    return;
            //}
            //if (BMI >= 18.5 && BMI < 24)
            //{
            //    Console.WriteLine("標準");
            //    Console.WriteLine("BMI值: " + BMI);
            //    return;
            //}
            //if (BMI >= 24 && BMI < 27)
            //{
            //    Console.WriteLine("過重");
            //    Console.WriteLine("BMI值: " + BMI);
            //    return;
            //}
            //if (BMI >= 27 && BMI < 30)
            //{
            //    Console.WriteLine("輕度肥胖");
            //    Console.WriteLine("BMI值: " + BMI);
            //    return;
            //}

            //if (BMI >= 30 && BMI < 35)
            //{
            //    Console.WriteLine("中度肥胖");
            //    Console.WriteLine("BMI值: " + BMI);
            //    return;
            //}

            //Console.WriteLine("重度肥胖");
            //Console.WriteLine("BMI值: " + BMI);
            #endregion

            #region 作業-單位換算

            //Console.WriteLine("單位換算表");
            //Console.WriteLine("請輸入金額:");
            //if (!int.TryParse(Console.ReadLine(), out int num))
            //{
            //    Console.WriteLine("請輸入正確金額");
            //    return;
            //}
            //// 7/5 => 1 7%5 => 2  / %
            //// 2/1 => 2

            //int a = num / 100000;
            //int b = (num - a * 100000) / 10000;
            //int c = (num - a * 100000 - b * 10000) / 1000;
            //int g = (num - a * 100000 - b * 10000 - c * 1000) / 500;
            //int d = (num - a * 100000 - b * 10000 - c * 1000 - g * 500) / 100;
            //int h = (num - a * 100000 - b * 10000 - c * 1000 - g * 500 - d * 100) / 50;
            //int e = (num - a * 100000 - b * 10000 - c * 1000 - g * 500 - d * 100 - h * 50) / 10;
            //int f = num - a * 100000 - b * 10000 - c * 1000 - g * 500 - d * 100 - h * 50 - e * 10;

            //if (a != 0)
            //{
            //    Console.WriteLine(a + "十萬" + b + "萬" + c + "千" + g + "五百" + d + "百" + h + "五十" + e + "十" + f);
            //    return;
            //}
            //if (b != 0)
            //{
            //    Console.WriteLine(b + "萬" + c + "千" + g + "五百" + d + "百" + h + "五十" + e + "十" + f); return;
            //}
            //if (c != 0)
            //{
            //    Console.WriteLine(c + "千" + g + "五百" + d + "百" + h + "五十" + e + "十" + f); return;
            //}
            //if (d != 0)
            //{
            //    Console.WriteLine(d + "百" + h + "五十" + e + "十" + f); return;
            //}

            //if (e != 0)
            //{
            //    Console.WriteLine(e + "十" + f); return;
            //}

            //Console.WriteLine(f);

            #endregion

            #region 作業訂正-單位換算V1: %與/ result用法

            //Console.WriteLine("單位換算表");
            //Console.WriteLine("請輸入金額:");
            //if (!int.TryParse(Console.ReadLine(), out int num))
            //{
            //    Console.WriteLine("請輸入正確金額");
            //    return;
            //}
            //// 7/5 => 1 7%5 => 2  / %
            //// 2/1 => 2
            //int a = num / 100000;
            //int b = (num % 100000) / 10000;
            //int c = (num % 10000) / 1000;
            //int d = (num % 1000) / 500;
            //int e = (num % 500) / 100;
            //int f = (num % 100) / 50;
            //int g = (num % 50) / 10;
            //int h = (num % 10) / 1;

            //string result = "";
            ////if (a != 0)
            ////    result += a + "十萬";
            //result += (a != 0) ? a + "十萬" : "";
            //result += (b != 0) ? b + "萬" : "";
            //result += (c != 0) ? c + "千" : "";
            //result += (d != 0) ? d + "五百" : "";
            //result += (e != 0) ? e + "百" : "";
            //result += (f != 0) ? f + "五十" : "";
            //result += (g != 0) ? g + "十" : "";
            //result += (h != 0) ? h.ToString() : "";
            ////if (b != 0)
            ////    result += b + "萬";
            ////if (c != 0)
            ////    result += c + "千";
            ////if (d != 0)
            ////    result += d + "五百";
            ////if (e != 0)
            ////    result += e + "百";
            ////if (f != 0)
            ////    result += f + "五十";
            ////if (g != 0)
            ////    result += g + "十";
            ////if (h != 0)
            ////    result += h;

            //Console.WriteLine(result);

            #endregion

            #region 作業訂正-單位換算V2: 三元運算子應用

            //Console.WriteLine("單位換算表");
            //Console.WriteLine("請輸入金額:");
            //if (!int.TryParse(Console.ReadLine(), out int num))
            //{
            //    Console.WriteLine("請輸入正確金額");
            //    return;
            //}   
            //int a = num / 100000;
            //int b = (num % 100000) / 10000;
            //int c = (num % 10000) / 1000;
            //int d = (num % 1000) / 500;
            //int e = (num % 500) / 100;
            //int f = (num % 100) / 50;
            //int g = (num % 50) / 10;
            //int h = (num % 10) / 1;

            //string result = "";
            //result += (a != 0) ? a + "十萬" : "";
            //result += (b != 0) ? b + "萬" : "";
            //result += (c != 0) ? c + "千" : "";
            //result += (d != 0) ? d + "五百" : "";
            //result += (e != 0) ? e + "百" : "";
            //result += (f != 0) ? f + "五十" : "";
            //result += (g != 0) ? g + "十" : "";
            //result += (h != 0) ? h.ToString() : "";

            //Console.WriteLine(result);

            #endregion

            Console.ReadKey();


        }
    }
}
