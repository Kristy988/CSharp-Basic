using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 遞迴練習_二_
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
            List<string> resultGroup = new List<string>();
            //for (int i = 0; i < stepGroups.Count; i++)
            //{

            //    for (int j = 0; j < stepGroups[i].Count; j++)
            //    {
            //        Console.WriteLine(stepGroups[i][j]);
            //    }
            //    Console.WriteLine("=======================");
            //}

            GetGroup(stepGroups, 0, smallGroup, resultGroup);
            for (int i = 0; i < resultGroup.Count; i++)
            {
                Console.WriteLine(resultGroup[i]);
                Console.WriteLine("============");
            }


            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1A_14_FC2_01_ASE - KR, MP3V5005GA_1A_14_FC2_01_ASE - KR
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1A_14_FC2_01_ASE - KR, MP3V5005GA_1B_14_FC2_01_ASE - KZ
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1A_14_FC2_01_ASE - KR, MP3V5005GA_6L_14_FC2_01_ASE - KC
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1B_14_FC2_01_ASE - KR, MP3V5005GA_1A_14_FC2_01_ASE - KR
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1B_14_FC2_01_ASE - KR, MP3V5005GA_1B_14_FC2_01_ASE - KZ
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_1B_14_FC2_01_ASE - KR, MP3V5005GA_6L_14_FC2_01_ASE - KC
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_6L_14_FC2_01_ASE - KR, MP3V5005GA_1A_14_FC2_01_ASE - KR
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_6L_14_FC2_01_ASE - KR, MP3V5005GA_1B_14_FC2_01_ASE - KZ
            //MP3V5004GP_6L_14_FH1_01_ASE - KR, MP3V5004GP_6L_14_FC2_01_ASE - KR, MP3V5005GA_6L_14_FC2_01_ASE - KC

            Console.ReadKey();
        }

        static void GetGroup(List<List<string>> stepGroups, int start, List<string> smallGroup, List<string> resultGroup)
        {
            //List<List<string>> group = new List<List<string>>();
            int i = start;

            if (smallGroup.Count == stepGroups.Count)
            {
                resultGroup.Add(String.Join(",", smallGroup));
                return;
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


    }
}
