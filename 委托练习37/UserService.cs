using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 委托练习37
{
    public delegate void UserOperateDelegate(string userName); //定义委托
    internal class UserService
    {
        public UserOperateDelegate userOperateDelegate;
        public void RegisterUser(string userName)
        {
            Console.WriteLine($"输出用户{userName}注册成功");
            userOperateDelegate?.Invoke(userName); //调用委托
        }
        public void LoginUser(string userName)
        {
            Console.WriteLine($"用户{userName}登录成功");
            userOperateDelegate?.Invoke(userName);//调用委托
        }
    }
}
