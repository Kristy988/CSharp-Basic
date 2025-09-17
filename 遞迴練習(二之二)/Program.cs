using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace 遞迴練習_二之二_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var steps = new List<Step>
            {
                new Step { StepOrder = 1, StageName = "MP3V5004GP_6L_14_FH1_01_ASE-KR" },
                new Step { StepOrder = 2, StageName = "MP3V5004GP_1A_14_FC2_01_ASE-KR" },
                new Step { StepOrder = 2, StageName  = "MP3V5004GP_1B_14_FC2_01_ASE-KR" },
                new Step { StepOrder = 2, StageName = "MP3V5004GP_6L_14_FC2_01_ASE-KR" },
                new Step { StepOrder = 3, StageName = "MP3V5005GA_1A_14_FC2_01_ASE-KR" },
                new Step { StepOrder = 3, StageName = "MP3V5005GA_1B_14_FC2_01_ASE-KZ" },
                new Step { StepOrder = 3, StageName = "MP3V5005GA_6L_14_FC2_01_ASE-KC" }
            };

            // 按 StepOrder 分组
            List<List<string>> stepGroups = steps.GroupBy(s => s.StepOrder)
                .OrderBy(g => g.Key)
                .Select(g => g.Select(s => s.StageName).ToList())
                .ToList();

            List<string> smallGroup = new List<string>();
            List<List<string>> resultGroup = new List<List<string>>();
            List<string> group = new List<string>();
            //GetGroup(stepGroups, 0, smallGroup, resultGroup);
            GenerateCombinations(stepGroups, 0, smallGroup, group);

            for (int i = 0; i < resultGroup.Count; i++)
            {
                for (int j = 0; j < resultGroup[i].Count; j++)
                {
                    Console.WriteLine(resultGroup[i][j]);
                }
                Console.WriteLine("============");
            }

            Console.ReadKey();
        }

        static void GetGroup(List<List<string>> stepGroups, int start, List<string> smallGroup, List<List<string>> resultGroup)
        {
            int i = start;
            if (smallGroup.Count == stepGroups.Count)
            {
                resultGroup.Add(smallGroup);

            }
            else
            {
                for (int j = 0; j < stepGroups[i].Count; j++)
                {

                    smallGroup.Add(stepGroups[i][j]);
                    GetGroup(stepGroups, i + 1, smallGroup, resultGroup);
                    smallGroup.RemoveAt(i);
                }
            }
        }

        private static void GenerateCombinations(List<List<string>> stepGroups, int stepIndex, List<string> current, List<string> combinations)
        {
            if (stepIndex == stepGroups.Count)
            {
                combinations.Add(string.Join(", ", current));
                return;
            }

            var options = stepGroups[stepIndex];
            foreach (var option in options)
            {
                current.Add(option);
                GenerateCombinations(stepGroups, stepIndex + 1, current, combinations);
                current.RemoveAt(current.Count - 1); // 回溯
            }
        }
    }
}

