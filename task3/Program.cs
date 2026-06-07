using Microsoft.EntityFrameworkCore;
using System;
using task3.Models;// عشان يشوف الموظفين والأقسام والمشاريع بتاعتنا

namespace task3
{
    class Program
    {
        static void Main(string[] args)
        {   
            using var context = new CompanyDbContext();
            context.Database.EnsureCreated();
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("(Company System)");
                Console.WriteLine("========================================");
                Console.WriteLine("1.Departments");
                Console.WriteLine("2.Employees");
                Console.WriteLine("3.Projects");

                Console.WriteLine("0.Exit");
                Console.WriteLine("========================================");
                Console.WriteLine("choose what U want");


                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Departments Management");
                        Console.WriteLine("1. Add New Department");
                        Console.WriteLine("2. Show All Departments");
                        Console.WriteLine("3. Edit Department");
                        Console.WriteLine("4. Delete Department");
                        Console.Write("Select an option (1-4): ");
                        string choice2 = Console.ReadLine();

                        if (choice2 == "1")
                        {
                            Console.Write("Enter Department Name: ");
                            string name = Console.ReadLine();

                            var d = new Department { Name = name };
                            context.Departments.Add(d);
                            context.SaveChanges();
                            Console.WriteLine("Department Added Successfully");
                        }
                        else if (choice2 == "2")
                        {
                            Console.WriteLine("Available Departments");
                            var list = context.Departments.Include(d => d.Employees).AsNoTracking().ToList();

                            if (list.Count == 0)
                            {
                                Console.WriteLine("No departments found");
                            }
                            else
                            {
                                for (int i = 0; i < list.Count; i++)
                                {
                                    var emps = list[i].Employees.Any()
                                        ? string.Join(", ", list[i].Employees.Select(e => e.Name))
                                        : "No Employees";

                                    Console.WriteLine($"{i + 1}. Department: {list[i].Name} | Employees: [{emps}]");
                                }
                            }
                        }
                        else if (choice2 == "3")
                        {
                            var list = context.Departments.Include(d => d.Employees).ToList();
                            if (list.Count == 0) { Console.WriteLine("No departments found"); break; }

                            Console.WriteLine("Select Department to Edit");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter department number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                var dept = list[idx];

                                Console.Write($"Enter New Name [Current: {dept.Name}] (Press Enter to keep): ");
                                string newName = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newName)) dept.Name = newName;

                                Console.Write("Do you want to assign an employee to this department? (y/n): ");
                                if (Console.ReadLine().ToLower() == "y")
                                {
                                    var emps = context.Employees.ToList();
                                    if (emps.Count == 0)
                                    {
                                        Console.WriteLine("No employees found to assign");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Available Employees");
                                        for (int i = 0; i < emps.Count; i++) Console.WriteLine($"{i + 1}. {emps[i].Name}");

                                        Console.Write($"Select Employee Number (1-{emps.Count}): ");
                                        int empIdx = int.Parse(Console.ReadLine()) - 1;

                                        if (empIdx >= 0 && empIdx < emps.Count)
                                        {
                                            emps[empIdx].DepartmentId = dept.Id;
                                            Console.WriteLine($"{emps[empIdx].Name} assigned to {dept.Name}");
                                        }
                                    }
                                }

                                context.SaveChanges();
                                Console.WriteLine("Changes saved");
                            }
                        }
                        else if (choice2 == "4")
                        {
                            var list = context.Departments.ToList();
                            if (list.Count == 0) { Console.WriteLine("No departments found to delete"); break; }

                            Console.WriteLine("Select Department to Delete");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter department number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                context.Departments.Remove(list[idx]);
                                context.SaveChanges();
                                Console.WriteLine("Department Deleted Successfully");
                            }
                        }
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Employees Management");
                        Console.WriteLine("1. Add New Employee");
                        Console.WriteLine("2. Show All Employees");
                        Console.WriteLine("3. Edit Employee");
                        Console.WriteLine("4. Delete Employee");
                        Console.Write("Select an option (1-4): ");
                        string empChoice = Console.ReadLine();

                        if (empChoice == "1")
                        {
                            var depts = context.Departments.AsNoTracking().ToList();
                            if (depts.Count == 0)
                            {
                                Console.WriteLine("Please add at least one department first");
                                break;
                            }

                            var emp = new Employee();
                            Console.Write("Enter Employee Name: ");
                            emp.Name = Console.ReadLine();

                            Console.Write("Enter Employee Salary: ");
                            emp.Salary = decimal.Parse(Console.ReadLine());

                            Console.WriteLine("Available Departments");
                            for (int i = 0; i < depts.Count; i++) Console.WriteLine($"{i + 1}. {depts[i].Name}");

                            Console.Write($"Select Department (1-{depts.Count}): ");
                            int dIdx = int.Parse(Console.ReadLine()) - 1;

                            if (dIdx >= 0 && dIdx < depts.Count)
                            {
                                emp.DepartmentId = depts[dIdx].Id;
                                context.Employees.Add(emp);
                                context.SaveChanges();
                                Console.WriteLine("Employee Added Successfully");
                            }
                        }
                        else if (empChoice == "2")
                        {
                            Console.WriteLine("Available Employees");
                            var list = context.Employees.Include(e => e.Department).Include(e => e.Projects).AsNoTracking().ToList();

                            if (list.Count == 0)
                            {
                                Console.WriteLine("No employees found");
                            }
                            else
                            {
                                for (int i = 0; i < list.Count; i++)
                                {
                                    var projs = list[i].Projects.Any()
                                        ? string.Join(", ", list[i].Projects.Select(p => p.Name))
                                        : "No Projects";

                                    Console.WriteLine($"{i + 1}. Name: {list[i].Name} | Salary: {list[i].Salary} | Dept: {list[i].Department?.Name} | Projects: [{projs}]");
                                }
                            }
                        }
                        else if (empChoice == "3")
                        {
                            var list = context.Employees.Include(e => e.Department).Include(e => e.Projects).ToList();
                            if (list.Count == 0) { Console.WriteLine("No employees found"); break; }

                            Console.WriteLine("Select Employee to Edit");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter employee number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                var emp = list[idx];

                                Console.Write($"Enter New Name [Current: {emp.Name}] (Press Enter to keep): ");
                                string newName = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newName)) emp.Name = newName;

                                Console.Write($"Enter New Salary [Current: {emp.Salary}] (Press Enter to keep): ");
                                string newSalary = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newSalary)) emp.Salary = decimal.Parse(newSalary);

                                Console.Write("Do you want to change the department? (y/n): ");
                                if (Console.ReadLine().ToLower() == "y")
                                {
                                    var depts = context.Departments.ToList();
                                    Console.WriteLine("Available Departments");
                                    for (int i = 0; i < depts.Count; i++) Console.WriteLine($"{i + 1}. {depts[i].Name}");

                                    Console.Write($"Select Department (1-{depts.Count}): ");
                                    int dIdx = int.Parse(Console.ReadLine()) - 1;
                                    if (dIdx >= 0 && dIdx < depts.Count) emp.DepartmentId = depts[dIdx].Id;
                                }

                                context.SaveChanges();
                                Console.WriteLine("Changes saved");
                            }
                        }
                        else if (empChoice == "4")
                        {
                            var list = context.Employees.ToList();
                            if (list.Count == 0) { Console.WriteLine("No employees found to delete"); break; }

                            Console.WriteLine("Select Employee to Delete");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter employee number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                context.Employees.Remove(list[idx]);
                                context.SaveChanges();
                                Console.WriteLine("Employee Deleted Successfully");
                            }
                        }
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Projects Management");
                        Console.WriteLine("1. Add New Project");
                        Console.WriteLine("2. Show All Projects");
                        Console.WriteLine("3. Edit Project & Manage Assignments");
                        Console.WriteLine("4. Delete Project");
                        Console.Write("Select an option (1-4): ");
                        string projChoice = Console.ReadLine();

                        if (projChoice == "1")
                        {
                            Console.Write("Enter Project Name: ");
                            string name = Console.ReadLine();

                            var p = new Project { Name = name };
                            context.Projects.Add(p);
                            context.SaveChanges();
                            Console.WriteLine("Project Added Successfully");
                        }
                        else if (projChoice == "2")
                        {
                            Console.WriteLine("Available Projects");
                            var list = context.Projects.Include(p => p.Employees).AsNoTracking().ToList();

                            if (list.Count == 0)
                            {
                                Console.WriteLine("No projects found");
                            }
                            else
                            {
                                for (int i = 0; i < list.Count; i++)
                                {
                                    var emps = list[i].Employees.Any()
                                        ? string.Join(", ", list[i].Employees.Select(e => e.Name))
                                        : "No Employees Assigned";

                                    Console.WriteLine($"{i + 1}. Project: {list[i].Name} | Employees: [{emps}]");
                                }
                            }
                        }
                        else if (projChoice == "3")
                        {
                            var list = context.Projects.Include(p => p.Employees).ToList();
                            if (list.Count == 0) { Console.WriteLine("No projects found"); break; }

                            Console.WriteLine("Select Project to Edit");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter project number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                var proj = list[idx];

                                Console.Write($"Enter New Name [Current: {proj.Name}] (Press Enter to keep): ");
                                string newName = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newName)) proj.Name = newName;

                                Console.WriteLine("1. Assign Employee to this Project");
                                Console.WriteLine("2. Remove Employee from this Project");
                                Console.WriteLine("3. Skip Assignment Management");
                                Console.Write("Select option (1-3): ");
                                string subChoice = Console.ReadLine();

                                if (subChoice == "1")
                                {
                                    var emps = context.Employees.ToList();
                                    Console.WriteLine("Available Employees");
                                    for (int i = 0; i < emps.Count; i++) Console.WriteLine($"{i + 1}. {emps[i].Name}");

                                    Console.Write($"Select Employee (1-{emps.Count}): ");
                                    int eIdx = int.Parse(Console.ReadLine()) - 1;

                                    if (eIdx >= 0 && eIdx < emps.Count)
                                    {
                                        var emp = emps[eIdx];
                                        if (!proj.Employees.Any(e => e.Id == emp.Id))
                                        {
                                            proj.Employees.Add(emp);
                                            Console.WriteLine($"{emp.Name} assigned to project");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Employee is already assigned to this project");
                                        }
                                    }
                                }
                                else if (subChoice == "2")
                                {
                                    var projEmps = proj.Employees.ToList();
                                    if (projEmps.Count == 0)
                                    {
                                        Console.WriteLine("No employees currently assigned to this project");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Assigned Employees");
                                        for (int i = 0; i < projEmps.Count; i++) Console.WriteLine($"{i + 1}. {projEmps[i].Name}");

                                        Console.Write($"Select Employee to Remove (1-{projEmps.Count}): ");
                                        int rIdx = int.Parse(Console.ReadLine()) - 1;

                                        if (rIdx >= 0 && rIdx < projEmps.Count)
                                        {
                                            proj.Employees.Remove(projEmps[rIdx]);
                                            Console.WriteLine($"{projEmps[rIdx].Name} removed from project");
                                        }
                                    }
                                }

                                context.SaveChanges();
                                Console.WriteLine("Changes saved");
                            }
                        }
                        else if (projChoice == "4")
                        {
                            var list = context.Projects.ToList();
                            if (list.Count == 0) { Console.WriteLine("No projects found to delete"); break; }

                            Console.WriteLine("Select Project to Delete");
                            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");

                            Console.Write($"Enter project number (1-{list.Count}): ");
                            int idx = int.Parse(Console.ReadLine()) - 1;

                            if (idx >= 0 && idx < list.Count)
                            {
                                context.Projects.Remove(list[idx]);
                                context.SaveChanges();
                                Console.WriteLine("Project Deleted Successfully");
                            }
                        }
                        break;








                }

                
                Console.WriteLine("\nreturn back to menu ");
                Console.ReadLine();
            }
        }
    }
}