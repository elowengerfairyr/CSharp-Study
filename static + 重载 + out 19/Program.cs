using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static___重载___out_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GymMember gymMember1 = new GymMember();
            gymMember1.MemberName = "小明";
            gymMember1.MemberAge = 88;
            gymMember1.RecordConsume();
            GymMember gymMember2 = new GymMember();
            gymMember2.MemberName = "小红";
            gymMember2.MemberAge = 25;
            gymMember2.RecordConsume(out string str);
            Console.WriteLine(str);
            Console.WriteLine($"所有会员总消费次数：{GymMember.TotalConsumeCount}");
        }
    }
}
