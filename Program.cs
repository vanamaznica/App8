using System;
using System.Linq;
using System.Collections.Generic;

class Firm
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public string Business { get; set; }
    public string Director { get; set; }
    public int EmployeesCount { get; set; }
    public string Address { get; set; }
    public List<Employee> Employees { get; set; }

    public Firm(string name, DateTime date, string business, string director,
        int count, string address)
    {
        Name = name;
        FoundationDate = date;
        Business = business;
        Director = director;
        EmployeesCount = count;
        Address = address;
        Employees = new List<Employee>();
    }
}

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public double Salary { get; set; }

    public Employee(string name, string position, string phone, string email, double salary)
    {
        FullName = name;
        Position = position;
        Phone = phone;
        Email = email;
        Salary = salary;
    }
}

class Program
{
    static int SumDigits(int number)
    {
        long n = Math.Abs((long)number);
        int sum = 0;

        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }

        return sum;
    }

    static void Main()
    {
        Firm[] firms =
        {
            new Firm("White Food", DateTime.Today.AddYears(-3), "Marketing",
                "John White", 150, "London"),

            new Firm("Black IT", DateTime.Today.AddDays(-123), "IT",
                "Michael Black", 250, "New York"),

            new Firm("Good Food", DateTime.Today.AddYears(-1), "Marketing",
                "Lionel Brown", 80, "London"),

            new Firm("White Company", DateTime.Today.AddYears(-4), "IT",
                "David Black", 350, "Paris"),

            new Firm("Tech Group", DateTime.Today.AddYears(-5), "Marketing",
                "James White", 200, "London")
        };

        firms[0].Employees.Add(new Employee("Lionel Messi", "Manager", "231234567", "lionel@gmail.com", 3000));
        firms[0].Employees.Add(new Employee("David Brown", "Developer", "441234567", "david@gmail.com", 4000));

        firms[1].Employees.Add(new Employee("John Smith", "Manager", "239876543", "john@gmail.com", 2500));
        firms[1].Employees.Add(new Employee("Michael Green", "Designer", "441111111", "michael@gmail.com", 2000));

        firms[2].Employees.Add(new Employee("Lionel White", "Manager", "231112233", "lionel@company.com", 3500));

        firms[3].Employees.Add(new Employee("Peter Black", "Developer", "551234567", "peter@gmail.com", 5000));

        firms[4].Employees.Add(new Employee("Daniel White", "Manager", "231234000", "daniel@gmail.com", 2800));

        Console.WriteLine("task 1 - query syntax");

        var q1 = from f in firms select f;
        Console.WriteLine("all firms:");
        foreach (var f in q1)
            Console.WriteLine(f.Name);

        var q2 = from f in firms where f.Name.Contains("Food") select f;
        Console.WriteLine("firms with food:");
        foreach (var f in q2)
            Console.WriteLine(f.Name);

        var q3 = from f in firms where f.Business == "Marketing" select f;
        Console.WriteLine("marketing firms:");
        foreach (var f in q3)
            Console.WriteLine(f.Name);

        var q4 = from f in firms
                 where f.Business == "Marketing" || f.Business == "IT"
                 select f;
        Console.WriteLine("marketing or it:");
        foreach (var f in q4)
            Console.WriteLine(f.Name);

        var q5 = from f in firms where f.EmployeesCount > 100 select f;
        Console.WriteLine("more than 100 employees:");
        foreach (var f in q5)
            Console.WriteLine(f.Name);

        var q6 = from f in firms
                 where f.EmployeesCount >= 100 && f.EmployeesCount <= 300
                 select f;
        Console.WriteLine("from 100 to 300 employees:");
        foreach (var f in q6)
            Console.WriteLine(f.Name);

        var q7 = from f in firms where f.Address.Contains("London") select f;
        Console.WriteLine("firms in london:");
        foreach (var f in q7)
            Console.WriteLine(f.Name);

        var q8 = from f in firms where f.Director.Split(' ').Last() == "White" select f;
        Console.WriteLine("directors with surname white:");
        foreach (var f in q8)
            Console.WriteLine(f.Name);

        var q9 = from f in firms
                 where f.FoundationDate < DateTime.Today.AddYears(-2)
                 select f;
        Console.WriteLine("founded more than 2 years ago:");
        foreach (var f in q9)
            Console.WriteLine(f.Name);

        var q10 = from f in firms
                  where f.FoundationDate.Date == DateTime.Today.AddDays(-123)
                  select f;
        Console.WriteLine("founded 123 days ago:");
        foreach (var f in q10)
            Console.WriteLine(f.Name);

        var q11 = from f in firms
                  where f.Director.Split(' ').Last() == "Black" && f.Name.Contains("White")
                  select f;
        Console.WriteLine("black director and white in name:");
        foreach (var f in q11)
            Console.WriteLine(f.Name);

        Console.WriteLine("\ntask 2 - extension methods");

        Console.WriteLine("all firms:");
        firms.ToList().ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("firms with food:");
        firms.Where(f => f.Name.Contains("Food")).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("marketing firms:");
        firms.Where(f => f.Business == "Marketing").ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("marketing or it:");
        firms.Where(f => f.Business == "Marketing" || f.Business == "IT").ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("more than 100 employees:");
        firms.Where(f => f.EmployeesCount > 100).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("from 100 to 300 employees:");
        firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("firms in london:");
        firms.Where(f => f.Address.Contains("London")).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("directors with surname white:");
        firms.Where(f => f.Director.Split(' ').Last() == "White").ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("founded more than 2 years ago:");
        firms.Where(f => f.FoundationDate < DateTime.Today.AddYears(-2)).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("founded 123 days ago:");
        firms.Where(f => f.FoundationDate.Date == DateTime.Today.AddDays(-123)).ToList()
            .ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("black director and white in name:");
        firms.Where(f => f.Director.Split(' ').Last() == "Black" && f.Name.Contains("White"))
            .ToList().ForEach(f => Console.WriteLine(f.Name));

        Console.WriteLine("\ntask 3 - employees");

        var employees1 = firms[0].Employees;
        Console.WriteLine("employees of white food:");
        foreach (var e in employees1)
            Console.WriteLine(e.FullName);

        var employees2 = firms[0].Employees.Where(e => e.Salary > 3000);
        Console.WriteLine("salary greater than 3000:");
        foreach (var e in employees2)
            Console.WriteLine(e.FullName);

        var employees3 = firms.SelectMany(f => f.Employees)
                              .Where(e => e.Position == "Manager");
        Console.WriteLine("all managers:");
        foreach (var e in employees3)
            Console.WriteLine(e.FullName);

        var employees4 = firms.SelectMany(f => f.Employees)
                              .Where(e => e.Phone.StartsWith("23"));
        Console.WriteLine("phone starts with 23:");
        foreach (var e in employees4)
            Console.WriteLine(e.FullName);

        var employees5 = firms.SelectMany(f => f.Employees)
                              .Where(e => e.Email.StartsWith("di"));
        Console.WriteLine("email starts with di:");
        foreach (var e in employees5)
            Console.WriteLine(e.FullName);

        var employees6 = firms.SelectMany(f => f.Employees)
                              .Where(e => e.FullName.Split(' ')[0] == "Lionel");
        Console.WriteLine("employees named lionel:");
        foreach (var e in employees6)
            Console.WriteLine(e.FullName);

        Console.WriteLine("\ntask 4 - sorting");

        int[] numbers = { 121, 75, 81, 99, 45, 123 };

        Array.Sort(numbers, (a, b) => SumDigits(a).CompareTo(SumDigits(b)));

        Console.WriteLine("ascending:");
        foreach (int number in numbers)
            Console.Write(number + " ");

        Console.WriteLine();

        Array.Sort(numbers, (a, b) => SumDigits(b).CompareTo(SumDigits(a)));

        Console.WriteLine("descending:");
        foreach (int number in numbers)
            Console.Write(number + " ");

        Console.WriteLine();
    }
}