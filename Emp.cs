using System;

interface IPayroll
{
    void CalculateSalary();
}

class Employee
{
    public string Name;
    public int Id;

    public Employee(string name, int id)
    {
        Name = name;
        Id = id;
    }

    public virtual void Display()
    {
        Console.WriteLine("Employee ID: " + Id);
        Console.WriteLine("Employee Name: " + Name);
    }
}

class FullTimeEmployee : Employee, IPayroll
{
    public double Salary;

    public FullTimeEmployee(string name, int id, double salary)
        : base(name, id)
    {
        Salary = salary;
    }

    public void CalculateSalary()
    {
        Console.WriteLine("Monthly Salary: " + Salary);
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine("Employee Type: Full Time");
    }
}

class Program
{
    static void Main()
    {
        FullTimeEmployee emp = new FullTimeEmployee("Jatin", 133315, 25000);

        emp.Display();
        emp.CalculateSalary();
    }
}
