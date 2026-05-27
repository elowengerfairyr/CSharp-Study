using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 代理练习38
{
    internal class MessageSender : IMessageSender
    {
        public void SendMessage(string msg)
        {
            Console.WriteLine($"发送消息:{msg}");
        }
    }
}
