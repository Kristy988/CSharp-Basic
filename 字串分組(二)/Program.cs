using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 字串分組_二_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Input: strs = ["eat", "tea", "tan", "ate", "nat", "bat"]
            //Output: [["bat"],["nat","tan"],["ate","eat","tea"]]

            //ASCII Code

            List<string> list = new List<string>() { "tea", "tan", "ate", "nat", "bat", "eat" };
            List<List<string>> result = GroupString(list);
            PrintResult(result);
            Console.ReadKey();
        }
        static List<List<string>> GroupString(List<string> inputs)
        {

            List<List<string>> result = new List<List<string>>();
            Dictionary<int, List<string>> dicts = new Dictionary<int, List<string>>();
            for (int i = 0; i < inputs.Count; i++)
            {
                int key = 0;
                for (int j = 0; j < inputs[i].Length; j++)
                {
                    key += inputs[i][j];

                }
                if (!dicts.ContainsKey(key))
                {
                    List<string> group = new List<string>
                    {
                        inputs[i]
                    };
                    dicts.Add(key, group);
                }
                else
                {
                    dicts[key].Add(inputs[i]);
                }

            }

            foreach (List<string> group in dicts.Values)
                result.Add(group);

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
                    Console.Write($"\"{str}\"");
                }
                Console.WriteLine("]");
            }

        }

    }
}
