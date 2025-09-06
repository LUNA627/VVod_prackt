using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Вводная_ЕпимаховДенис_ПР_31
{
    internal class Program
    {
        static List<Student> students = new List<Student>();
        static void Main (string[] args)
        {
        
            while (true)
            {
                Console.WriteLine("\n---МЕНЮ---");
                Console.WriteLine("1 - Ввод нового студента");
                Console.WriteLine("2 - Список всех студентов");
                Console.WriteLine("3 - Средний возраст студентов");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                    {
                        AddStudent();
                        break;
                    }
                    case "2":
                    {
                        ShowListStudent();
                        break;
                    }
                    case "3":
                    {
                        ShowAvegareStudent();
                        break;
                    }
                }
            }

        }

        static void AddStudent()
        {
            Console.WriteLine("\nДобавление нового студента");
            Console.WriteLine("Нужно ввести минимум 3 студента\n");
            while (true)
            {
                Console.Write("Введите имя: ");
                string name = Console.ReadLine();


                Console.Write("Введите возраст: ");
                if (int.TryParse(Console.ReadLine(), out int age) && age > 0)
                {
                   
                    students.Add(new Student(name, age));
                    Console.WriteLine("Новый студент добавлен!\n");
                    if (students.Count == 3)
                        break;

                }
                else
                {
                    Console.WriteLine("Некорректный возраст.");
                }
               
            }
        }


        static void ShowListStudent()
        {
            Console.WriteLine("\nСписок студентов");
            if (students.Count == 0)
            {
                Console.WriteLine("Список студентов пуст");
                return;
            }

            Console.WriteLine($"Количество студентов {students.Count}");

            foreach (var student in students)
            {
                Console.WriteLine($"{student.ToString()}");
            }
        }

        static void ShowAvegareStudent()
        {
            
            Console.WriteLine("\nСредний возраст студентов");
            if (students.Count == 0 )
            {
                Console.WriteLine("Список студентов пуст");
                return;
            }

            int sum = 0;

            for (int i = 0; i < students.Count; i++)
            {
                sum += students[i].Age;
            }
            
            double avegare = (double)sum / students.Count;

            Console.WriteLine($"Средний возраст студентов - {avegare}");
        }
    }
}
