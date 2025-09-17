using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 動態規劃
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int price = 14;
            int[] coins = { 1, 2, 7, 10 };
            //Console.WriteLine(coinChange(coins, price));
            int c = coinChange(coins, price);
            Console.ReadKey();
        }


        public static int coinChange(int[] coins, int price)
        {
            int[] coinUse = new int[price + 1];
            int[] f = new int[price + 1];
            f[0] = 0;
            int location = 0;

            for (int i = 1; i <= price; i++)
            {
                f[i] = int.MaxValue;
            }

            for (int i = 1; i <= price; i++) // 1~14 price
            {
                //for (int j = 0; j < coins.Length; j++) // 1 2 7 10 coin
                //{
                //    if (i >= coins[j] && f[i - coins[j]] != int.MaxValue)
                //    {
                //        f[i] = Math.Min(f[i], f[i - coins[j]] + 1);
                //        if (f[i - coins[j]] + 1 <= f[i] && f[i] != int.MaxValue)
                //        {
                //            coinUse[i] = coins[j];

                //        }
                //    }
                //}

                foreach (int coin in coins)
                {
                    if (i - coin >= 0 && f[i - coin] != int.MaxValue)
                    {
                        if (f[i] > f[i - coin] + 1)
                        {
                            f[i] = f[i - coin] + 1;
                            //location = i - coin;
                            coinUse[i] = coin;
                        }
                    }
                }

            }
            // 反向追蹤硬幣面額
            List<int> resultCoins = new List<int>();
            int currentAmount = price;
            while (currentAmount > 0)
            {
                int coin = coinUse[currentAmount];
                resultCoins.Add(coin);
                currentAmount -= coin;
            }

            foreach (int coin in resultCoins)
            {
                Console.WriteLine(coin);
            }
            return f[price];
        }
    }
}
