using BAL.Data;
using BAL.Interface;
using BAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reposetrory
{
    public class EmployeeRepo : IEmployee
    {
        private readonly AppDbContext _context;
        public EmployeeRepo(AppDbContext context)
        {
            _context = context;
        }

        public void AddEmployee(Employees employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }

        public Employees Edit(int id, Employees emp)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                employee.Name = emp.Name;
                employee.Department = emp.Department;
                employee.Position = emp.Position;
                employee.Salary = emp.Salary;
                _context.SaveChanges();
            }
            return employee;
        }

        public IEnumerable<Employees> GetAllEmployees()
        {
            return _context.Employees.ToList();
        }

        public Employees GetById(int id)
        {
            return _context.Employees.Find(id);
        }

       
    }
}
