using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace list练习27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> list = new List<Book>();
            Book book1 = new Book(1, "书1", 10m);
            Book book2 = new Book(2, "书2", 20m);
            Book book3 = new Book(3, "书3", 30m);
            list.Add(book1);
            list.Add(book2);
            list.Add(book3);
            Console.WriteLine("修改前:");
            foreach (Book book in list)
            {
                Console.WriteLine(book);
            }
            list[1].Price = 200m; // decimal必须加m
            bool isExist = list.Exists(b => b.Name == "书2"); // 这个要记住
            Console.WriteLine("存在:"+isExist);
            Console.WriteLine("修改后:");
            foreach (Book book in list)
            {
                Console.WriteLine(book);
            }
            list.RemoveAt(0);
            Console.WriteLine(list.Count);
            Console.WriteLine(list.Capacity);
        }
    }
}
