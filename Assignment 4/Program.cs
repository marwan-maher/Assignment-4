using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //Console.WriteLine("Days of the Week ");

            //Array days = Enum.GetValues(typeof(WeekDays));

            //for (int i = 0; i < days.Length; i++)
            //{
            //    Console.WriteLine(days.GetValue(i));
            //}
            #endregion
            #region 2

            //Person[] people = new Person[3];

            //people[0] = new Person("Marwan", 25);
            //people[1] = new Person("Yasmin", 23);
            //people[2] = new Person("Yousef", 1);

            //Console.WriteLine("Details of Persons:");
            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Name: {people[i].Name}, Age: {people[i].Age}");
            //}
            #endregion
            #region 3
            //Console.WriteLine("Enter a season name (Spring, Summer, Autumn, Winter):");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Season season))
            //{
            //    switch (season)
            //    {
            //        case Season.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;
            //        case Season.Summer:
            //            Console.WriteLine("Summer: June to August");
            //            break;
            //        case Season.Autumn:
            //            Console.WriteLine("Autumn: September to November");
            //            break;
            //        case Season.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season name. Please enter Spring, Summer, Autumn, or Winter.");
            //}
            #endregion
            #region 4
            //Permissions userPerm = Permissions.None;

            //userPerm |= Permissions.Read;
            //userPerm |= Permissions.Write;

            //Console.WriteLine("User Permissions: " + userPerm);

            //userPerm &= ~Permissions.Write;
            //Console.WriteLine("After removing Write: " + userPerm);

            //if ((userPerm & Permissions.Read) == Permissions.Read)
            //    Console.WriteLine("User has Read permission");
            //else
            //    Console.WriteLine("User does not have Read permission");

            #endregion
            #region 5
            //Console.WriteLine("Enter a color name:");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Colors color))
            //{
            //    if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
            //        Console.WriteLine($"{color} is a Primary Color.");
            //    else
            //        Console.WriteLine($"{color} is NOT a Primary Color.");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid color entered.");
            //}
            #endregion
            #region 6 
            //Console.WriteLine("Enter coordinates of first point (x1 y1):");
            //string[] input1 = Console.ReadLine().Split();
            //Point p1 = new Point(double.Parse(input1[0]), double.Parse(input1[1]));

            //Console.WriteLine("Enter coordinates of second point (x2 y2):");
            //string[] input2 = Console.ReadLine().Split();
            //Point p2 = new Point(double.Parse(input2[0]), double.Parse(input2[1]));

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"Distance between points = {distance}");
            #endregion
            #region 7
            //Person_1[] people = new Person_1[3];

            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Enter name of person {i + 1}:");
            //    string name = Console.ReadLine();

            //    Console.WriteLine($"Enter age of person {i + 1}:");
            //    int age = int.Parse(Console.ReadLine());

            //    people[i] = new Person_1(name, age);
            //}

            //Person_1 oldest = people[0];
            //for (int i = 1; i < people.Length; i++)
            //{
            //    if (people[i].Age > oldest.Age)
            //        oldest = people[i];
            //}

            //Console.WriteLine($"The oldest person is {oldest.Name}, Age = {oldest.Age}");
            #endregion
        }
    }
}
