using System;
using System.Collections.Generic;

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }
}

class Student
{
    public int RollNumber { get; set;}
    public string Name { get; set;}
}

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
}

class Program7
{
    static void run()
    {
        Repository<Student> studentRepository =
            new Repository<Student>();

        studentRepository.Add(
            new Student { RollNumber = 101, Name = "Devesh" }
        );

        Repository<Employee > employeeRepository =
            new Repository<Employee>();

        employeeRepository.Add(
            new Employee { Id = 1, Name = "Rahul" }
        );

        Console.WriteLine("Student:");
        foreach (Student s in studentRepository.GetAll())
        {
            Console.WriteLine(s.RollNumber + " " + s.Name);
        }

        Console.WriteLine("\nEmployee:");
        foreach (Employee e in employeeRepository.GetAll())
        {
            Console.WriteLine(e.Id + " " + e.Name);
        }
    }
}