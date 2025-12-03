using System;

class Student
{
    private string name;
    private int id;
    private double gpa;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public double Gpa
    {
        get { return gpa; }
        set
        {
            if (value >= 0 && value <= 4)
                gpa = value;
            else
            {
                Console.WriteLine("Invalid GPA");
                gpa = 0;
            }
        }
    }

    public void DisplayRecord()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("ID: " + id);
        Console.WriteLine("GPA: " + gpa);
    }
}

class Program
{
    static void Main()
    {
        Student s1 = new Student();
        s1.Name = "Ali";
        s1.Id = 1;
        s1.Gpa = 3;

        Student s2 = new Student();
        s2.Name = "Omar";
        s2.Id = 2;
        s2.Gpa = 10; //بس قيمة غلط للتجربة 

        s1.DisplayRecord();
        Console.WriteLine();
        s2.DisplayRecord();
    }
}