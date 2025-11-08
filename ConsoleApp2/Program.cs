using Azure;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Xml.Serialization;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");

            var db = new AppDbContext();

            var student = new Student
            {
                FullName = "Artem",
                Age = 17,
                Email = "test@adsdw",
                Grades = 9
            };

            while (true)
            {
                Console.WriteLine("1 - вписати студента");
                Console.WriteLine("2 - вивести студентів");
                Console.WriteLine("3 - вихід");
                Console.WriteLine("4 - оновити дані");
                Console.WriteLine("5 - видалити студента");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("ім я");
                    string name = Console.ReadLine();

                    Console.WriteLine("Вік");
                    int age = int.Parse(Console.ReadLine());

                    Console.WriteLine("Імейл");
                    string email = Console.ReadLine();

                    Console.WriteLine("Оцінка");
                    int grades = int.Parse(Console.ReadLine());

                    var stu = new Student
                    {
                        FullName = name,
                        Age = age,
                        Email = email,
                        Grades = grades
                    };

                    db.Students.Add(stu);
                    db.SaveChanges();
                    Console.WriteLine("Save!\n");
                }
                else if (choice == "2")
                {
                    var students = db.Students.ToList();


                    Console.WriteLine("Id-Name-----Age----Email----Grades--------------------------------");
                    foreach (var i in students)
                    {
               
                        Console.WriteLine($"{i.Id}-{i.FullName}-, -{i.Age}-, -{i.Email}-, -{i.Grades}-");
                        Console.WriteLine("----------------------------------------------------------");
                    }

                    Console.WriteLine();
                }
                else if (choice == "3")
                {
                    break;
                }

                if (choice == "4")
                {
                    Console.WriteLine("Введіть ID студента для оновлення:");
                    int id = int.Parse(Console.ReadLine());

                    var stu = db.Students.Find(id); 
                    if (stu == null)
                    {
                        Console.WriteLine("Студента не знайдено!");
                        return; 
                    }

                    Console.WriteLine($"Поточне ім'я: {stu.FullName}");
                    Console.WriteLine("Введіть нове ім'я (або залиште порожнім, щоб не змінювати):");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        stu.FullName = newName;


                    Console.WriteLine($"Поточний вік: {stu.Age}");
                    Console.WriteLine("Введіть новий вік (або залиште порожнім):");
                    string newAgeInput = Console.ReadLine();
                    if (int.TryParse(newAgeInput, out int newAge))
                        stu.Age = newAge;


                    Console.WriteLine($"Поточний email: {stu.Email}");
                    Console.WriteLine("Введіть новий email (або залиште порожнім):");
                    string newEmail = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newEmail))
                        stu.Email = newEmail;


                    Console.WriteLine($"Поточні оцінки: {stu.Grades}");
                    Console.WriteLine("Введіть нові оцінки (або залиште порожнім):");
                    string newGradesInput = Console.ReadLine();
                    if (int.TryParse(newGradesInput, out int newGrades))
                        stu.Grades = newGrades;


                    db.SaveChanges(); 
                    Console.WriteLine("Дані студента оновлено!\n");
                }

                if (choice == "5")
                {
                    Console.WriteLine("Введіть ID студента для видалення:");
                    int id = int.Parse(Console.ReadLine());

                    var stu = db.Students.Find(id);
                    if (stu == null)
                    {
                        Console.WriteLine("Студента не знайдено!");
                        return;
                    }

                    Console.WriteLine($"Точно видалити {stu.FullName}? (yes/no)");
                    string confirm = Console.ReadLine();

                    if (confirm.ToLower() == "yes")
                    {
                        db.Students.Remove(stu); 
                        db.SaveChanges();       
                        Console.WriteLine("Студента видалено!\n");
                    }
                    else
                    {
                        Console.WriteLine("Видалення скасовано.\n");
                    }
                }
            }
        }
    }
}
