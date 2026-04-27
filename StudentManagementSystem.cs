using System;
using System.Collections.Generic;

class Student
{
    public int RollNo { get; set; }
    public string Name { get; set; }
    public int Marks { get; set; }

    public void Display()
    {
        Console.WriteLine($"Roll No: {RollNo}, Name: {Name}, Marks: {Marks}");
    }
}

class Program
{
    static List<Student> studentList = new List<Student>();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n=== Student Management System ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student by Roll No");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddStudent();
                    break;
                case 2:
                    ViewAllStudents();
                    break;
                case 3:
                    SearchStudent();
                    break;
                case 4:
                    Console.WriteLine("Exiting... Thank you!");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }
        } while (choice != 4);
    }

    static void AddStudent()
    {
        try
        {
            Student s = new Student();
            Console.Write("Enter Roll No: ");
            s.RollNo = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name: ");
            s.Name = Console.ReadLine();
            Console.Write("Enter Marks: ");
            s.Marks = Convert.ToInt32(Console.ReadLine());

            studentList.Add(s);
            Console.WriteLine("Student added successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: Please enter valid data. " + ex.Message);
        }
    }

    static void ViewAllStudents()
    {
        if (studentList.Count == 0)
        {
            Console.WriteLine("No students found!");
            return;
        }

        Console.WriteLine("\n--- All Students ---");
        foreach (Student s in studentList)
        {
            s.Display();
        }
    }

    static void SearchStudent()
    {
        Console.Write("Enter Roll No to search: ");
        int rollNo = Convert.ToInt32(Console.ReadLine());
        bool found = false;

        foreach (Student s in studentList)
        {
            if (s.RollNo == rollNo)
            {
                Console.WriteLine("Student Found:");
                s.Display();
                found = true;
                break;
            }
        }

        if (!found)
            Console.WriteLine("Student not found!");
    }
}