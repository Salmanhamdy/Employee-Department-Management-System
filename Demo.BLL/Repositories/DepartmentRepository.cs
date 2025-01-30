using Demo.BLL.Interfaces;
using Demo.DAL.Contexts;
using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>,IDepartmentRepository
    {
        public DepartmentRepository(MVCProjecrDbContext dbContext):base(dbContext)
        {
            
        }

        #region non Generic
        //private readonly MVCProjecrDbContext _projecrDbContext;
        //public DepartmentRepository(MVCProjecrDbContext dbContext)
        //{
        //    _projecrDbContext = dbContext;

        //}
        //public int Add(Department department)
        //{
        //    _projecrDbContext.Add(department);
        //    return _projecrDbContext.SaveChanges();
        //}

        //public int Delete(Department department)
        //{
        //    _projecrDbContext.Remove(department);
        //    return _projecrDbContext.SaveChanges();
        //}

        //public IEnumerable<Department> GetAll()
        //=>_projecrDbContext.Departments.ToList();


        //public Department Getbyid(int id)
        //{
        //    //var department=_projecrDbContext.Departments.Local.Where(d=>d.Id==id).FirstOrDefault();
        //    //if (department is null)
        //    //    department = _projecrDbContext.Departments.Where(d => d.Id==id).FirstOrDefault();
        //    //return department;
        //    return _projecrDbContext.Departments.Find(id);
        //}

        //public int Update(Department department)
        //{
        //    _projecrDbContext.Update(department);
        //    return _projecrDbContext.SaveChanges();
        //} 
        #endregion
    }
}
