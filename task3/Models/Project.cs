using System;
using System.Collections.Generic;
using System.Text;

namespace task3.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}
