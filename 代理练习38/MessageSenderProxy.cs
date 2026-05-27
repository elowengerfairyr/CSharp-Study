using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 代理练习38
{
    internal class MessageSenderProxy : IMessageSender  // ① 实现接口
    {
        private IMessageSender _realSender;// ② 持有真实对象
        public MessageSenderProxy(IMessageSender real) // ③ 构造注入
        {
            _realSender = real;
        }
        public void SendMessage(string message)// ④ 实现同名方法
        {
            Console.WriteLine("代理：准备发送消息");
            _realSender.SendMessage(message);
            Console.WriteLine("代理：消息发送完成");
        }
    }
}
