using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace 字串分組
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            #region Dictionary 使用
            //Dictionary<string, int> dicts = new Dictionary<string, int>();
            //dicts.Add("A", 1);
            //dicts.Add("B", 2);
            //dicts.Add("C", 3);
            //dicts.Add("D", 4);
            //dicts.Add("E", 5);


            //foreach (var item in dicts)
            //{

            //    Console.WriteLine(item.Value);
            //}

            //Dictionary<string, int> dicts = new Dictionary<string, int>();

            //string input = "AABBCCCCCD";
            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (dicts.ContainsKey(input[i].ToString()))
            //    {
            //        dicts[input[i].ToString()]++;
            //    }
            //    else
            //    {
            //        dicts.Add(input[i].ToString(), 1);
            //    }
            //}


            //string maxKey = "";
            //int maxcount = 0;
            //foreach (var item in dicts)
            //{
            //    if (item.Value > maxcount)
            //    {
            //        maxcount = item.Value;
            //        maxKey = item.Key;
            //    }

            //}

            //Console.WriteLine(maxKey);

            #endregion

            //String str1 = "eat";
            //string str2 = "ate";
            //bool isEqual = IsorNotTheSame(str1, str2);
            //Console.WriteLine(isEqual);



            List<string> list = new List<string>() { "tea", "tan", "ate", "nat", "bat", "eat" };
            List<List<string>> result = GroupString(list);
            PrintResult(result);





            Console.ReadKey();
        }







        /// <summary>
        /// 將字元建檔進Dictionary
        /// </summary>
        /// <param name="input">傳入string</param>
        /// <returns>回傳dictionary</returns>
        static Dictionary<string, int> StringGroup(string input)
        {
            Dictionary<string, int> dicts = new Dictionary<string, int>();


            for (int i = 0; i < input.Length; i++)
            {
                if (dicts.ContainsKey(input[i].ToString()))
                {
                    dicts[input[i].ToString()]++;
                }
                else
                {
                    dicts.Add(input[i].ToString(), 1);
                }
            }
            return dicts;
        }

        /// <summary>
        /// 比對字元是否有相同
        /// </summary>
        /// <param name="input">傳入string</param>
        /// <param name="dicts">傳入歸類好字元的dictionary</param>
        /// <returns>回傳一個bool <c>true </c>字元組合與歸檔的dictionary相同 <c>false </c>字元組合與歸檔的dictionary不相同  </returns>
        static bool CheckCharisTheSame(string input, Dictionary<string, int> dicts)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (dicts.ContainsKey((input[i].ToString())))
                {
                    dicts[input[i].ToString()]--;
                }
                else
                {
                    return false;
                }
            }

            foreach (var item in dicts)
            {
                if (item.Value > 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 比對兩字串字元組成是否相同 
        /// </summary>
        /// <param name="str1">傳入第一個string</param>
        /// <param name="str2">傳入第二個string</param>
        /// <returns>回傳一個boolean <c>true </c>兩字串組合相同  <c>false </c>兩字串組成不相同 </returns>
        static bool SameCharOrNot(string str1, string str2)
        {
            Dictionary<string, int> dicts = StringGroup(str1);
            bool isEqual = CheckCharisTheSame(str2, dicts);
            return isEqual;
        }

        /// <summary>
        /// 將字串歸類入dictionary
        /// </summary>
        /// <param name="input">傳入一個string</param>
        /// <returns>回傳建檔的dictionary</returns>
        static Dictionary<string, int> InputWord(string input)
        {
            Dictionary<string, int> dicts = new Dictionary<string, int>();

            dicts.Add(input, 1);

            return dicts;
        }

        /// <summary>
        /// 比對字串是否存在於List中
        /// </summary>
        /// <param name="input">傳入一個list</param>
        /// <param name="dicts">傳入建檔的dictionary</param>
        /// <returns>回傳一個boolean <c>true</c>字串存在於建檔的dictionary中 <c>false </c>字串不存在於建檔的dictionary中 </returns>
        static bool CheckIfinGroup(List<string> input, Dictionary<string, int> dicts)
        {
            for (int i = 0; i < input.Count; i++)
            {
                if (dicts.ContainsKey((input[i])))
                {
                    dicts[input[i].ToString()]--;
                }

            }

            foreach (var item in dicts)
            {
                if (item.Value > 0)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 字串是否存在於陣列中
        /// </summary>
        /// <param name="str1">傳入一個string</param>
        /// <param name="input">傳入一個list</param>
        /// <returns>回傳一個boolean <c>true</c>字串存在與list中 <c>false</c>字串不存在於list中 </returns>
        static bool InGroupOrNot(string str1, List<string> input)
        {
            Dictionary<string, int> dicts = InputWord(str1);
            bool isEqual = CheckIfinGroup(input, dicts);
            return isEqual;
        }

        static Dictionary<string, bool> InputWords(List<string> input)
        {
            Dictionary<string, bool> dicts = new Dictionary<string, bool>();
            for (int i = 0; i < input.Count; i++)
            {
                dicts.Add((input[i]).ToString(), false);
            }
            return dicts;
        }


        /// <summary>
        /// 傳入一個陣列分析其字串組合是否相同 並將其歸類
        /// </summary>
        /// <param name="inputs">傳入一個list</param>
        /// <returns>回傳一個list 其中已將相同元素組成字串歸為一個list </returns>
        static List<List<string>> GroupString(List<string> inputs)
        {
            //Input: strs = ["eat", "tea", "tan", "ate", "nat", "bat"]
            //Output: [["bat"],["nat","tan"],["ate","eat","tea"]]
            List<List<string>> result = new List<List<string>>();
            Dictionary<string, bool> dicts = InputWords(inputs);
            for (int i = 0; i < inputs.Count; i++)
            {
                List<string> group = new List<string>();

                if (!dicts[inputs[i]])
                {
                    group.Add(inputs[i]);
                    dicts[inputs[i]] = true;
                    for (int j = i + 1; j < inputs.Count; j++)
                    {
                        bool isSame = SameCharOrNot(inputs[i], inputs[j]);
                        if (isSame)
                        {
                            group.Add(inputs[j]);
                            dicts[inputs[j]] = true;
                        }
                    }
                    result.Add(group);
                }

            }

            var hasLast = dicts.Where(x => x.Value == false).ToList();
            if (hasLast.Count() > 0)
            {
                result.Add(new List<string>() { hasLast[0].Key });
            }






            #region Old Code
            //for (int i = 0; i < inputs.Count; i++)
            //{
            //    List<string> group = new List<string>();
            //    for (int j = 0; j < inputs.Count; j++)
            //    {
            //        bool IisInGroup = InGroupOrNot(inputs[i], group);
            //        bool isSame = SameCharOrNot(inputs[i], inputs[j]);
            //        if (inputs[i] != inputs[j])
            //        {
            //            if (isSame)
            //            {
            //                if (!IisInGroup)
            //                {
            //                    group.Add(inputs[i]);
            //                }
            //                group.Add(inputs[j]);
            //                bool JisInGroup = InGroupOrNot(inputs[j], group);
            //                if (JisInGroup)
            //                {
            //                    inputs.RemoveAt(j);
            //                }
            //            }

            //            if (!isSame)
            //            {
            //                if (!IisInGroup)
            //                {
            //                    group.Add(inputs[i]);
            //                }
            //            }
            //        }
            //    }
            //    result.Add(group);
            //}
            #endregion
            return result;
        }

        /// <summary>
        /// print分組的字串
        /// </summary>
        /// <param name="result"> 傳入已分組完成的list<list<string>> </param>
        static void PrintResult(List<List<string>> result)
        {
            int c = 1;
            foreach (var group in result)
            {
                Console.WriteLine($"第{c++}組:");
                Console.Write("[");
                foreach (string str in group)
                {
                    Console.Write("'" + str + "'");
                }
                Console.WriteLine("]");
            }

        }

    }
}
