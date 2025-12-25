using System;
namespace CSharp_Coding_Practice
{
   public class Program
    {
        public static void Main(string[] args)
        {
            int  total = 0;
            int totalMaxMarks = 300;

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            for(int i = 0; i < 3; i++)
            {
                Console.Write($"Enter marks of Subject {i+1}: ");
                int  marks = int.Parse(Console.ReadLine());
                total += marks;
            }
            double percentage = (total / (double)totalMaxMarks) * 100;
            
            Console.WriteLine("======================================================");
            Console.WriteLine($"\nStudent Name: {name}");
            Console.WriteLine($"Total Marks: {total}");
            Console.WriteLine($"Percentage: {percentage:F2}%");

            if (percentage >= 80)
            {
                Console.WriteLine("Grade: A");
            }
            else if (percentage >= 60)
            {
                Console.WriteLine("Grade: B");
            }
            else if (percentage >= 40)
            {
                Console.WriteLine("Grade: C");
            }
            else
            {
                Console.WriteLine("Grade: Fail");
            }


        }
    }
}
