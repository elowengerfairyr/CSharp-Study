using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 封装属性14
{
    internal class EmployeeSalary
    {
        private string _empName;
        private double _baseSalary;
        private double _bonus = 0;

        public string EmpName { get => _empName; }
        public double BaseSalary
        {
            get => _baseSalary;

            set
            {
                if (value < 0)
                {
                    _baseSalary = 0;
                }
                else
                if (value > 50000)
                {
                    _baseSalary = 50000;
                }
                else
                {
                    _baseSalary = value;
                }

            }
        }
        public double Bonus { get => _bonus; set => _bonus = value; }
        public EmployeeSalary()
        {

        }

        public EmployeeSalary(string empName, double baseSalary)
        {
            _empName = empName;
            BaseSalary = baseSalary;

        }
        public string CalcTotalSalary()
        {
            return $"基本工资：{BaseSalary}元 | 奖金：{Bonus}元 | 总薪资：{BaseSalary + Bonus}元";
        }
    }
}
