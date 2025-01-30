using Demo.BLL.Interfaces;
using Demo.DAL.Contexts;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository   
    {
        private readonly MVCProjecrDbContext _dbContext;

        public EmployeeRepository(MVCProjecrDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<Employee> GetbyAddress(string address)
         =>_dbContext.Employees.Where(E => E.Address == address);

        public IQueryable<Employee> search(string name)
        {
            var result = from emp in _dbContext.Employees.Include(d=>d.Department)
                         where (emp.Name.ToLower().Contains(name.ToLower()))
                         select emp;
            return result;
        }
    }
}

