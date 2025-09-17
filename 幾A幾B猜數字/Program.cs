using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 幾A幾B猜數字
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Num num = new Num();
            int RandomNumberGenerated = num.GenerateRandomNumber();
            int NumberInput = num.PlayerInputNumber();
            bool IsTheSameNumber = num.CompareNumIsCorrect(RandomNumberGenerated, NumberInput);
            (int CorrectPlace, int InCorrectPlace) = num.GetResult(CorrectPlace, InCorrectPlace);
            while (!IsTheSameNumber)
            {
                NumberInput = num.PlayerInputNumber();
                (int CorrectPlace, int InCorrectPlace) = num.GetResult(CorrectPlace, InCorrectPlace);
                IsTheSameNumber = num.CompareNumIsCorrect(RandomNumberGenerated, NumberInput);

                if (IsTheSameNumber)
                {
                    Console.WriteLine("猜中了，答案就是：" + RandomNumberGenerated);
                    break;
                }
            }

            // 電腦要產生四個不重複的隨機數字 玩家要去猜電腦的數字，數字對且位置正確 則A+1,數字對但位置不正確 則B+1 直到4A遊戲結束
            //string guess = Console.ReadLine();
            //int[] ints = new int[answers.Length];

            //int[] answers = new int[4];

            //for (int i = 0; i < answers.Length; i++)
            //{
            //    Random random = new Random(Guid.NewGuid().GetHashCode());
            //    answers[i] = random.Next(0, 10);
            //    for (int j = 0; j < answers.Length; j++)
            //    {
            //        if (answers[i].ToString() == answers[j].ToString())
            //        {
            //            if (i != j)
            //            {
            //                answers[i] = random.Next(0, 10);
            //                j = -1;
            //            }

            //        }
            //    }
            //}
            //foreach (var edm in answers)
            //    Console.Write(edm);

            //Console.WriteLine();



            //for (int i = 0; i < guess.Length; i++)
            //{

            //    ints[i] = int.Parse(guess[i].ToString());
            //}

            //int a = 0;
            //int b = 0;
            //for (int i = 0; i < answers.Length; i++)
            //{

            //    for (int j = 0; j < guess.Length; j++)
            //    {

            //        if (answers[i].ToString() == guess[j].ToString())
            //        {
            //            if (i != j)
            //                b++;
            //            else
            //                a++;
            //        }
            //    }

            //}
            ////Console.WriteLine("{0}A{1}B", a, b);
            //Console.WriteLine($"{a}A{b}B");

            int[] RandomNumber = RandomNum(4);
            while (true)
            {
                int[] AnswerNumber = InputNum(4);
                (int Result1, int Result2) = GetResult(RandomNumber, AnswerNumber);
                if (Result1 == 4)
                {
                    Console.WriteLine("Correct!");
                    break;
                }
                else
                {
                    Console.WriteLine(Result1 + "A" + Result2 + "B");
                    continue;
                }

            }



            Console.ReadKey();
        }
        /// <summary>
        /// 產生N個不重複的隨機數字
        /// </summary>
        /// <param name="num">傳入需要的字數</param>
        /// <returns>回傳n個不重複的隨機數字陣列</returns>
        static int[] RandomNum(int num)
        {
            int[] answers = new int[num];

            #region 巢狀迴圈的版本 Old Version
            //for (int i = 0; i < answers.Length; i++)
            //{
            //    Random random = new Random(Guid.NewGuid().GetHashCode());
            //    answers[i] = random.Next(0, 10);
            //    for (int j = 0; j < answers.Length; j++)
            //    {
            //        if (answers[i].ToString() == answers[j].ToString())
            //        {
            //            if (i != j)
            //            {
            //                answers[i] = random.Next(0, 10);
            //                j = -1;
            //            }

            //        }
            //    }
            //}
            #endregion

            int[] list = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int i = list.Length - 1; i >= 0; i--)
            {
                Random random = new Random(Guid.NewGuid().GetHashCode());
                int n = random.Next(0, i + 1);
                int x = list[i];
                list[i] = list[n];
                list[n] = x;
            }
            for (int i = 0; i < num; i++)
            {
                answers[i] = list[i];
            }

            return answers;

        }
        /// <summary>
        /// 輸出N個不重複的數字
        /// </summary>
        /// <param name="num">傳入需要的字數</param>
        /// <returns>回傳n個不重複的數字陣列</returns>
        static int[] InputNum(int num)
        {
            HashSet<int> set = new HashSet<int>();
            int[] answers = new int[num];

            while (true)
            {
                string inputNumber = Console.ReadLine();
                if (!int.TryParse(inputNumber, out int n))
                {
                    Console.WriteLine("請輸入正確的數字");
                    continue;
                }
                if (inputNumber.Length != num)
                {
                    Console.WriteLine("請輸入正確的數字字數");
                    continue;
                }
                bool isRepeat = false;
                for (int i = 0; i < num; i++)
                {
                    if (!set.Add(inputNumber[i]))
                    {
                        isRepeat = true;
                        Console.WriteLine("請輸入不重複的數字");
                        set.Clear();
                    }
                }
                if (isRepeat)
                    continue;

                for (int i = 0; i < inputNumber.Length; i++)
                {
                    answers[i] = int.Parse(inputNumber[i].ToString());
                }
                break;
            }
            return answers;
        }
        /// <summary>
        /// 回傳數字比對結果XAYB (X+Y <=N
        /// </summary>
        /// <param name="randomInt">n個不重複的隨機數字陣列</param>
        /// <param name="InputInt">n個不重複的數字陣列</param>
        /// <returns>int1 =數字對且位置正確; int2=數字對但位置不正確  </returns>

        static (int, int) GetResult(int[] randomInt, int[] InputInt)
        {

            int a = 0;
            int b = 0;
            for (int i = 0; i < randomInt.Length; i++)
            {

                for (int j = 0; j < InputInt.Length; j++)
                {

                    if (randomInt[i].ToString() == InputInt[j].ToString())
                    {
                        if (i != j)
                            b++;
                        else
                            a++;
                    }
                }
            }

            return (a, b);

        }
    }
}
