using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace File_类与_FileInfo_类练习31
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "note.txt";
            if (!File.Exists(path))
            {
                using (File.Create(path)) { } // using 会自动释放流，无需手动 Close，杜绝占用
            }
            File.WriteAllText(path, "姓名：张三班级：计算机一班学习内容：C#文件操作");
            FileInfo fileInfo = new FileInfo(path);
            Console.WriteLine($"文件名:{fileInfo.Name}");
            Console.WriteLine($"完整路径:{fileInfo.FullName}");
            Console.WriteLine($"文件大小:{fileInfo.Length}");
            Console.WriteLine($"创建时间:{fileInfo.CreationTime}");
            Console.WriteLine($"最后修改时间:{fileInfo.LastWriteTime}");
            string note_copy = "note_copy.txt";
            string note_new = "note_new.txt";
            File.Copy(path, note_copy, true);
            if (File.Exists(note_new))
            {
                File.Delete(note_new);
            }
            File.Move(note_copy, note_new);
            File.Delete(note_new);
        }
    }
}
