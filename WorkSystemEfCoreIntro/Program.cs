using Microsoft.EntityFrameworkCore;
using WorkSystemEfCoreIntro.Context;
using WorkSystemEfCoreIntro.Models;

class Program
{
    static void Main()
    {
        using AppDbContext db = new AppDbContext();
        db.Database.Migrate();

    MENU:
        Console.WriteLine("\n--- Xos Gelmisiniz ---");
        Console.WriteLine("1. Department yarat");
        Console.WriteLine("2. Department sil");
        Console.WriteLine("3. Departmentleri goster");
        Console.WriteLine("4. Employee yarat");
        Console.WriteLine("5. Employee sil");
        Console.WriteLine("6. Employee-leri goster");
        Console.WriteLine("0. Exit");

        Console.Write("Secim: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                CreateDepartment(db);
                goto MENU;

            case "2":
                DeleteDepartment(db);
                goto MENU;

            case "3":
                ShowDepartments(db);
                goto MENU;

            case "4":
                CreateEmployee(db);
                goto MENU;

            case "5":
                DeleteEmployee(db);
                goto MENU;

            case "6":
                ShowEmployees(db);
                goto MENU;

            case "0":
                return;

            default:
                Console.WriteLine("Yanlis secim!");
                goto MENU;
        }
    }
    static void CreateDepartment(AppDbContext db)
    {
        Console.Write("Ad: ");
        string name = Console.ReadLine();

        int capacity;
        do
        {
            Console.Write("Capacity : ");
        }
        while (!int.TryParse(Console.ReadLine(), out capacity) || capacity <= 0);


        db.Departments.Add(new Department
        {
            Name = name,
            Capacity = capacity
        });

        db.SaveChanges();
        Console.WriteLine("Department yaradildi.");
    }

    //Department Delete methodu
    static void DeleteDepartment(AppDbContext db)
    {
        ShowDepartments(db);
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        var dep = db.Departments.Find(id);
        if (dep == null)
        {
            Console.WriteLine("Tapilmadi.");
            return;
        }

        db.Departments.Remove(dep);
        db.SaveChanges();
        Console.WriteLine("Department silindi.");
    }

    // Show Departments
    static void ShowDepartments(AppDbContext db)
    {
        var deps = db.Departments.ToList();
        foreach (var d in deps)
        {
            Console.WriteLine($"{d.Id} - {d.Name} (Capacity: {d.Capacity})");
        }
    }

    // Create Employee 
    static void CreateEmployee(AppDbContext db)
    {
        ShowDepartments(db);
        Console.Write("Department ID: ");
        int depId = int.Parse(Console.ReadLine());

        var department = db.Departments
            .Include(d => d.Employees)
            .FirstOrDefault(d => d.Id == depId);

        if (department == null)
        {
            Console.WriteLine("Department tapilmadi.");
            return;
        }

        if (department.Employees.Count >= department.Capacity)
        {
            Console.WriteLine("Bu department doludur. Employee elave etmek olmaz!");
            return;
        }

        Console.Write("Ad: ");
        string name = Console.ReadLine();

        decimal salary;
        do
        {
            Console.Write("Salary : ");
        }
        while (!decimal.TryParse(Console.ReadLine(), out salary) || salary <= 0);


        db.Employees.Add(new Employee
        {
            Name = name,
            Salary = salary,
            DepartmentId = depId
        });

        db.SaveChanges();
        Console.WriteLine("Employee elave olundu.");
    }

    //  Employee delete methodu
    static void DeleteEmployee(AppDbContext db)
    {
        ShowEmployees(db);
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        var emp = db.Employees.Find(id);
        if (emp == null)
        {
            Console.WriteLine("Tapilmadi.");
            return;
        }

        db.Employees.Remove(emp);
        db.SaveChanges();
        Console.WriteLine("Employee silindi.");
    }

    // Show Employee by department name
    static void ShowEmployees(AppDbContext db)
    {
        var employees = db.Employees.Include(e => e.Department).ToList();

        foreach (var e in employees)
        {
            Console.WriteLine($"{e.Id} - {e.Name} | {e.Salary} | {e.Department.Name}");
        }
    }
}
