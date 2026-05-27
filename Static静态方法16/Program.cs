using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static静态方法16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClassScore classScore1 = new ClassScore("张三",85);
            classScore1.ShowStudentScore();
            ClassScore classScore2 = new ClassScore("李四", 92);
            classScore2.ShowStudentScore();
            ClassScore classScore3 = new ClassScore("王五", 78);
            classScore3.ShowStudentScore();
            double avgScore = ClassScore.CalcClassAvgScore();
            Console.WriteLine($"全班数学平均分：{avgScore:F1}分");
        }
    }
}
