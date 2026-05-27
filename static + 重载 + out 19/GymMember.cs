using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static___重载___out_19
{
    internal class GymMember
    {
        private string _memberName;
        private int _memberAge;
        private int _consumeCount = 0;

        public string MemberName { get => _memberName; set => _memberName = value; }
        public int MemberAge
        {
            get => _memberAge; 
            set
            {
                if (value < 18) _memberAge = 18;
                else if (value > 80) _memberAge = 80;
                else  _memberAge = value; 
            }
        }
        public int ConsumeCount { get => _consumeCount; }

        private static int _totalConsumeCount = 0;
        public static int TotalConsumeCount { get => _totalConsumeCount;}
        public void RecordConsume()
        {
            _consumeCount++;
            _totalConsumeCount++;
            Console.WriteLine($"【{MemberName}】消费成功！累计消费：{ConsumeCount} 次");
        }
        public void RecordConsume(out string consumeMsg)
        {
            _consumeCount++;
            _totalConsumeCount++;
            consumeMsg = $"【{MemberName}】消费成功！累计消费：{ConsumeCount} 次";
        }

    }
}
