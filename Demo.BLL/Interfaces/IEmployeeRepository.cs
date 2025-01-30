using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
    public interface IEmployeeRepository:IGenericRepository<Employee> 
    {
        //IEnumerable<Employee> GetAll();
        //Employee Getbyid(int id);
        //int Add(Employee employee);
        //int Update(Employee employee);
        //int Delete(Employee employee);
        IQueryable<Employee> GetbyAddress(string address);
        IQueryable<Employee> search(string name);

    }
}
