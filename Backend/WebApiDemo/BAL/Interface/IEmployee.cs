using BAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IEmployee
    {
        IEnumerable<Employees> GetAllEmployees();
        Employees GetById(int id);
        Employees Edit(int id,Employees emp);
        void AddEmployee(Employees employee);
    
        void DeleteEmployee(int id);

    }
}
