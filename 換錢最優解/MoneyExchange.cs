using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace 換錢最優解
{
    internal class MoneyExchange
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            #region 換錢最優解 第一版
            //int TotalMoney = 29580;

            //int a = TotalMoney / 1000;
            //int b = (TotalMoney % 1000) / 500;
            //int c = (TotalMoney % 500) / 100;
            //int d = (TotalMoney % 100) / 50;
            //int e = (TotalMoney % 50) / 10;
            //int f = (TotalMoney % 10) / 5;
            //int g = TotalMoney % 5;

            //string[] result = new string[7];
            //result[0] = (a != 0) ? a + "張1000 " : "";
            //result[1] = (b != 0) ? b + "張500 " : "";
            //result[2] = (c != 0) ? c + "張100 " : "";
            //result[3] = (d != 0) ? d + "個50 " : "";
            //result[4] = (e != 0) ? e + "個10 " : "";
            //result[5] = (f != 0) ? f + "個5 " : "";
            //result[6] = (g != 0) ? g + "個1" : "";

            //foreach (string s in result)
            //{
            //    if (s != "")
            //        Console.WriteLine(s);
            //}
            #endregion

            #region 換錢最優解 第二版
            //int TotalMoney = 29580;
            //Dictionary<string, int> result_dict = new Dictionary<string, int>();
            //result_dict.Add("1000", a);
            //result_dict.Add("500", b);
            //result_dict.Add("100", c);
            //result_dict.Add("50", d);
            //result_dict.Add("10", e);
            //result_dict.Add("5", f);
            //result_dict.Add("1", g);

            //foreach (var s in result_dict)
            //{
            //    if (s.Value != 0)
            //        Console.WriteLine(s);
            //}

            //int[] CashCategory = { 1000, 500, 100, 50, 10, 5, 1 };
            //Dictionary<int, int> dicts = new Dictionary<int, int>();
            //for (int i = 0; i < CashCategory.Length; i++)
            //{
            //    if (i == 0)
            //        dicts.Add(CashCategory[i], TotalMoney / CashCategory[i]);
            //    else
            //        dicts.Add(CashCategory[i], (TotalMoney % CashCategory[i - 1]) / CashCategory[i]);
            //}

            //foreach (var dict in dicts)
            //{
            //    if (dict.Value != 0)
            //        Console.WriteLine(dict);
            //}

            #endregion

            #region 換錢最優解 第三版
            //int[] money = { 1000, 500, 100, 50, 10, 5, 1 };
            //int point = 0;
            //int num = 29580;
            //Dictionary<int, int> record = new Dictionary<int, int>();
            //while (num > 0)
            //{
            //    if (num >= money[point])
            //    {
            //        if (!record.ContainsKey(money[point]))
            //        {
            //            num -= money[point];
            //            record.Add(money[point], 1);
            //        }
            //        else
            //        {
            //            num -= money[point];
            //            record[money[point]]++;
            //        }
            //    }
            //    else
            //    {
            //        point++;
            //    }
            //}
            #endregion

            #region 背包問題
            ////建檔 <價格,庫存>
            ////    限制:重量
            ////    球MaxProfit
            ////int Weight = 0;
            ////int MaxProfit = 0;

            //int MaxWeight = 20;
            //int Profit = 0;
            //int i = 0;
            //int[] StockPrice = { 1000, 700, 500, 200, 100 };
            //int[] StockAmount = { 1, 1, 2, 3, 5 };
            //int[] StockWeight = { 6, 5, 4, 2, 1 };

            //while (MaxWeight > 0)
            //{
            //    if (MaxWeight >= StockWeight[i])
            //    {
            //        Profit += StockPrice[i];
            //        MaxWeight -= StockWeight[i];
            //        StockAmount[i]--;
            //    }
            //    else
            //        i++;
            //    if (StockAmount[i] == 0)
            //        i++;
            //}
            //Console.WriteLine(Profit+"W");


            #endregion

            #region Coin Change 
            ////硬幣種類 1 2 7 10
            ////目標價格 14
            //int price = 4;
            //int[] coins = { 1, 2, 7, 10 };

            //int changeAmount = coinChange(coins, price);
            //Console.WriteLine(changeAmount);

            #endregion

            #region 背包-水果

            int[] weight = { 4, 5, 2, 1, 6 };
            int[] value = { 4500, 5700, 2250, 1100, 6700 };
            int MaxWeight = 8;

            Console.WriteLine(FruitBackPack(weight, value, MaxWeight));



            #endregion





            Console.ReadKey();
        }

        public static int coinChange(int[] coins, int price)
        {
            int[] f = new int[price + 1];


            f[0] = 0;
            for (int i = 1; i <= price; i++)
            {
                f[i] = int.MaxValue;
                for (int j = 0; j < coins.Length; j++)
                {
                    if (i >= coins[j] && f[i - coins[j]] != int.MaxValue)
                    {
                        f[i] = Math.Min(f[i], f[i - coins[j]] + 1);
                        // f(Price-Coin Value)+已減去的一枚硬幣
                    }
                }
                if (f[price] == int.MinValue)
                    f[price] = -1;
            }
            return f[price];

        }

        public static int FruitBackPack(int[] weight, int[] value, int MaxWeight)
        {
            Array.Sort(weight);
            Array.Sort(value);
            int[] f = new int[MaxWeight + 1];
            //儲存最大重量
            for (int i = 0; i < MaxWeight + 1; i++)
            {
                f[i] = i;
                for (int j = 0; j < value.Length; j++)
                {

                    if (i >= weight[j])
                        f[i] = Math.Max(f[i], f[i - weight[j]] + value[j]);

                }
            }
            return f[MaxWeight];
        }

    }
}
