using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static静态方法16
{
    internal class ClassScore
    {
        private string _studentName;
        private int _mathScore;
        private static int _totalStudentCount = 0;
        private static int _totalMathScore = 0;

        public static int TotalStudentCount { get => _totalStudentCount; }
        public static int TotalMathScore { get => _totalMathScore; }
        public string StudentName { get => _studentName; set => _studentName = value; }
        
        public ClassScore(string studentName, int mathScore)
        {
            StudentName = studentName;
            _mathScore = mathScore;
            _totalStudentCount++;
            _totalMathScore += mathScore;
        }
        public void ShowStudentScore()
        {
            Console.WriteLine($"学生【{StudentName}】数学成绩：{_mathScore} 分");
        }
        public static double CalcClassAvgScore()
        {
            return (double)TotalMathScore / TotalStudentCount; // 这个一定要强转
        }
    }
}
