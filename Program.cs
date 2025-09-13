using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_84
{
    internal class Program
    {
        static void AddStudent(ref List<string> names, ref List<List<int>> grades)
        {
            Console.Write("please enter the name : ");
            names.Add(Console.ReadLine());

            List<int> empty = new List<int>();
            grades.Add(empty);
        }

        static void Addgrade(ref List<string> names, ref List<List<int>> grades)
        {
            string name;
            Console.WriteLine("please enter the name : ");
            name = Console.ReadLine();

            int i, subjects;

            for (i = 0; i < names.Count; i++)
            {
                if ((names[i] != name && i == ((names.Count) - 1)))
                {
                    Console.WriteLine("the name is not exist ");
                    break;
                }
                else if (names[i] == name)
                {
                    break;
                }
                else
                {
                    continue;
                }
            }

            Console.WriteLine("how many subject you have ? ");
            subjects = int.Parse(Console.ReadLine());

            for (int j = 0; j < subjects; ++j)
            {
                Console.Write($"enter the grade of subject{j + 1}: ");
                grades[i].Add(int.Parse(Console.ReadLine()));
            }
        }
        static void StudentAverage(ref List<string> names, ref List<List<int>> grades)
        {
            int sum = 0;
            double avg;
            string name;
            Console.WriteLine("please enter the name : ");
            name = Console.ReadLine();
            int i;
            for (i = 0; i < names.Count; i++)
            {
                if ((names[i] != name && i == ((names.Count) - 1)))
                {
                    Console.WriteLine("the name is not exist ");
                    break;
                }
                else if (names[i] == name)
                {
                    break;
                }
                else
                {
                    continue;
                }
            }

            foreach (int item in grades[i])
            {
                sum += item;
                Console.WriteLine(item);
            }
            avg = sum / grades[i].Count;
            Console.WriteLine($"the average of grases = {avg}");
        }
        static void Display(ref List<string> names, ref List<List<int>> grades)
        {
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"{names[i]} -> ");
                foreach (int item in grades[i])
                {
                    Console.WriteLine(item);
                }
            }

        }
        static void Main(string[] args)
        {
            List<string> studentNames = new List<string>();
            List<List<int>> sudentGrades = new List<List<int>>();
            int menu;
            Console.WriteLine(" 0 -> add student \n 1 -> add grade \n 2 -> claculate student average \n 3 -> display content \n 4-> exit");

            while (true)
            {
                Console.WriteLine("please enter the number of operation : ");
                menu = int.Parse(Console.ReadLine());
                if (menu == 0)
                {
                    AddStudent(ref studentNames, ref sudentGrades);
                }
                else if (menu == 1)
                {
                    Addgrade(ref studentNames, ref sudentGrades);
                }
                else if (menu == 2)
                {
                    StudentAverage(ref studentNames, ref sudentGrades);
                }
                else if (menu == 3)
                {
                    Display(ref studentNames, ref sudentGrades);
                }
                else if (menu == 4)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("invalid input");
                    break;
                }
            }
        }
    }
}
