using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 委托练习37
{
    //public delegate void UserOperateDelegate(string userName); //定义委托
    internal class UserService2
    {
        // public UserOperateDelegate UserOperateDelegate;
        // event:禁止 = 赋值，保护委托链不被覆盖
        // Action<string> 系统自带的委托  无返回值的 等于你自己写的 delegate void (string)
        // Func<string,int> 系统自带的委托  有返回值的 这个后续自己看吧

        public event Action<string> UserOperateDelegate;
        public void RegisterUser(string userName)
        {
            Console.WriteLine($"输出用户{userName}注册成功");
            UserOperateDelegate?.Invoke(userName); //调用委托
        }
        public void LoginUser(string userName)
        {
            Console.WriteLine($"用户{userName}登录成功");
            UserOperateDelegate?.Invoke(userName);//调用委托
        }
    }
}
