using System;
public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime DOB { get; set; }
    public string Email { get; set; }
    public Person(int id, string name, DateTime dob, string email)
    {
        Id = id;
        Name = name;
        DOB = dob;
        Email = email;
    }
}
public class Student
{
    public string RollNo { get; set; }
    public string Department { get; set; }
    public int CurrentSemester { get; set; }
    public Student(string rollno, string department, int currentsemester)
    {
        RollNo = rollno;
        Department = department;
        CurrentSemester = currentsemester;
    }
}
public class Teacher
{
    public string EmployeeId { get; set; }
    public string Department { get; set; }
    public int YearsOfExperience { get; set; }
    public Teacher(string employeeId, string department, int yearsOfExperience)
    {
        EmployeeId = employeeId;
        Department = department;
        YearsOfExperience = yearsOfExperience;
    }
}
public class Repository<Tkey, Tvalue>
{
    private Dictionary<Tkey, Tvalue> items = new Dictionary<Tkey, Tvalue>();
    public void Add(Tkey key, Tvalue value) => items.Add(key, value);
    public Tvalue GetById(Tkey key) => items[key];
    public void GetAll() 
    { 
        foreach (var item in items.Values) 
        {
            var person = item as Person;
            if (person != null) 
            {
                Console.WriteLine(person.Name); 
            }
        }
    }
    public void  Update(Tkey key, Tvalue value)
    {
        if (items.ContainsKey(key))
        {
            items[key] = value;
        }
        else
        {
            Console.WriteLine($"Key {key} not found.");
        }
    }
    public void DeleteById(Tkey key)
    {
        items.Remove(key);
    }
}