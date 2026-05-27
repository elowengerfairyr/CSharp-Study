using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 代理练习38
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IMessageSender proxy = new MessageSenderProxy(new MessageSender());
            proxy.SendMessage("hello");
        }
    }
}
