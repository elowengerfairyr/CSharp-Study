using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace switch_case练习03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int choice;
            bool isQuit = false;
            do
            {
                Console.WriteLine("===== 改装菜单 =====");
                Console.WriteLine("① 查看改装项目");
                Console.WriteLine("② 选择改装套餐");
                Console.WriteLine("③ 退出系统");
                Console.Write("请选择：");
                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("请输入正确的数字");
                    Console.Write("请选择：");
                }
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("1. 外观复古贴膜：8000 元 2. 发动机性能升级：15000 元 3. 内饰翻新：10000 元");
                        break;
                    case 2:
                        Console.WriteLine("请输入用户输入套餐编号");
                        int hao;
                        while (!int.TryParse(Console.ReadLine(), out hao))
                        {
                            Console.WriteLine("输入错误，请重新输入！");
                            Console.Write("请输入套餐编号：");
                        }

                        if (hao == 1)
                        {
                            Console.WriteLine("您已选择外观复古贴膜改装套餐，费用 8000 元，3 个工作日后可取车！");
                        }
                        else if (hao == 2)
                        {
                            Console.WriteLine("您已选择发动机性能升级，费用 15000 元，3 个工作日后可取车！");

                        }
                        else if (hao == 3)
                        {
                            Console.WriteLine("您已选择内饰翻新，费用 10000 元，3 个工作日后可取车！");

                        }
                        break;
                    case 3:
                        Console.WriteLine("感谢光临复古汽车改装店，再见！");
                        isQuit = true;
                        break;
                    default:
                        Console.WriteLine("输入错误");
                        break;

                }
                if (isQuit)
                {
                    break;
                }



            } while (true);
        }
    }
}
