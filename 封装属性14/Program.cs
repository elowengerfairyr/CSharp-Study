using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 封装属性14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeSalary employeeSalary = new EmployeeSalary("张三", 50000);
            employeeSalary.Bonus = 2000;
            Console.WriteLine($"员工【{employeeSalary.EmpName}】薪资信息");
            string str = employeeSalary.CalcTotalSalary();
            Console.WriteLine(str);
        }
    }
}
