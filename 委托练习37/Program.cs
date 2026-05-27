using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 委托练习37
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 练习用的
            UserService userService = new UserService();
            userService.userOperateDelegate = Method1; //把方法名赋值给委托
            userService.userOperateDelegate += Method2;//第二个方法名赋值给委托
            userService.RegisterUser("张三");//调用方法
            userService.LoginUser("李四");//调用方法
            //工作用的
            //UserService2 userService2 = new UserService2();
            //userService2.UserOperateDelegate += Method1;
            //userService2.UserOperateDelegate += Method2;

        }
        public static void Method1(string userName)
        {
            Console.WriteLine($"通知：用户{userName}操作完成");
        }
        public static void Method2(string userName)
        {
            Console.WriteLine($"日志：记录用户{userName}操作");
        }
    }
}
