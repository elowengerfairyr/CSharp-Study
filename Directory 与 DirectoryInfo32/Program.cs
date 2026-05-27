using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Directory_与_DirectoryInfo32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"E:\bbb"; 
            Console.WriteLine("准备创建文件夹");
            Directory.CreateDirectory(path);
            Console.WriteLine("文件夹创建成功");
            Console.WriteLine("准备创建文件");
            string fileA = Path.Combine(path, "a.txt");
            string fileB = Path.Combine(path, "b.txt");
            using (File.Create(fileA)) { };
            using (File.Create(fileB)) { };
            Console.WriteLine("文件创建成功");
            DirectoryInfo directoryInfo = new DirectoryInfo(path);
            Console.WriteLine($"文件夹名称:{directoryInfo.Name}");
            Console.WriteLine($"完整路径:{directoryInfo.FullName}");
            Console.WriteLine($"创建时间:{directoryInfo.CreationTime}");
            string[] files = Directory.GetFiles(path);
            string str = string.Join(",", files);
            Console.WriteLine($"文件路径:{str}");
            string[] dirs = Directory.GetDirectories(path);
            string dir = string.Join(",", dirs);
            Console.WriteLine($"文件夹路径:{dir}");
            Console.WriteLine("准备删除");
            Directory.Delete(path,true);
            Console.WriteLine("删除成功");


        }
    }
}
