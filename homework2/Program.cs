using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework2
{
    class Student
    {
        public int Id;
        public int Chinese;
        public int English;
        public int Math;
        public double Average => (Chinese + English + Math) / 3.0;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var students = new List<Student>();
            while (true)
            {
                Console.Write("學號（0結束）: ");
                int id = int.Parse(Console.ReadLine());
                if (id == 0) break;

                Console.Write("國文: ");
                int chinese = int.Parse(Console.ReadLine());
                Console.Write("英文: ");
                int english = int.Parse(Console.ReadLine());
                Console.Write("數學: ");
                int math = int.Parse(Console.ReadLine());

                students.Add(new Student { Id = id, Chinese = chinese, English = english, Math = math });
            }

            Console.WriteLine("\n學號\t國文\t英文\t數學\t平均");
            foreach (var s in students)
                Console.WriteLine($"{s.Id}\t{s.Chinese}\t{s.English}\t{s.Math}\t{s.Average:F2}");

            Console.WriteLine($"國文平均: {students.Average(s => s.Chinese):F2}");
            Console.WriteLine($"英文平均: {students.Average(s => s.English):F2}");
            Console.WriteLine($"數學平均: {students.Average(s => s.Math):F2}");
        }
    }
}
