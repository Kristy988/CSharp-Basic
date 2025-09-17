using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 字串分組2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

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

            //String str1 = "eat";
            //string str2 = "ate";
            //bool isEqual = IsorNotTheSame(str1, str2);
            //Console.WriteLine(isEqual);



            List<string> list = new List<string>() { "tea", "tan", "ate", "nat", "bat", "eat" };
            List<List<string>> result = GroupString(list);
            PrintResult(result);




            Console.ReadKey();
        }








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

        static bool SameCharOrNot(string str1, string str2)
        {
            Dictionary<string, int> dicts = StringGroup(str1);
            bool isEqual = CheckCharisTheSame(str2, dicts);
            return isEqual;
        }

        static Dictionary<string, int> InputWord(string input)
        {
            Dictionary<string, int> dicts = new Dictionary<string, int>();

            dicts.Add(input, 1);

            return dicts;
        }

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

        static bool InGroupOrNot(string str1, List<string> input)
        {
            Dictionary<string, int> dicts = InputWord(str1);
            bool isEqual = CheckIfinGroup(input, dicts);
            return isEqual;
        }


        static List<List<string>> GroupString(List<string> inputs)
        {
            //Input: strs = ["eat", "tea", "tan", "ate", "nat", "bat"]
            //Output: [["bat"],["nat","tan"],["ate","eat","tea"]]
            List<List<string>> result = new List<List<string>>();

            for (int i = 0; i < inputs.Count; i++)
            {
                List<string> group = new List<string>();
                for (int j = 0; j < inputs.Count; j++)
                {
                    bool IisInGroup = InGroupOrNot(inputs[i], group);
                    bool isSame = SameCharOrNot(inputs[i], inputs[j]);
                    if (inputs[i] != inputs[j])
                    {
                        if (isSame)
                        {
                            if (!IisInGroup)
                            {
                                group.Add(inputs[i]);
                            }
                            group.Add(inputs[j]);
                            bool JisInGroup = InGroupOrNot(inputs[j], group);
                            if (JisInGroup)
                            {
                                inputs.RemoveAt(j);
                            }
                        }

                        if (!isSame)
                        {
                            if (!IisInGroup)
                            {
                                group.Add(inputs[i]);
                            }
                        }
                    }
                }
                result.Add(group);
            }
            return result;
        }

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
