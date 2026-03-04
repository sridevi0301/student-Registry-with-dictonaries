using System;
public class Program
{
    public static void Main(string[] args)
    {
        var repo = new Repository<int, Person>();
        var person = new Person(1, "John Doe", new DateTime(1990, 1, 1), "john.doe@gmail.com");
        repo.Add(person.Id, person);
        var student = new Student("CS101", "Computer Science", 3);
        var studentPerson = new Person(2, "Jane Smith", new DateTime(1995, 5, 15), "jane.smith@gmail.com");
        repo.Add(studentPerson.Id, studentPerson);
        var teacher = new Teacher("EMP001", "Mathematics", 10);
        var teacherPerson = new Person(3, "Dr. Brown", new DateTime(1980, 3, 20), "brown.doctor@gmail.com");
        repo.Add(teacherPerson.Id, teacherPerson);
        Console.WriteLine("\n Get by Id (2)");
        var result = repo.GetById(2);
        Console.WriteLine($"Found Person: {result.Name}, Email: {result.Email}");
        Console.WriteLine("\n All");
        repo.GetAll();
        Console.WriteLine("\nUpdating");
        var Updateperson = new Person(1, "bob updated", new DateTime(1999, 4, 5), "joe.bob@gmail.com");
        Console.WriteLine("updated");
        Console.WriteLine($"Id 1: {repo.GetById(1).Name},Email: {repo.GetById(1).Email}");
        Console.WriteLine("\n Deleting Person with ID 3");
        repo.DeleteById(3);
        Console.WriteLine("\n All after deletion");
        repo.GetAll();
    }
}