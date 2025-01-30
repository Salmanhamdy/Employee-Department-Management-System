using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.PL.Helpers;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Buffers;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IUintOfWork _uintOfWork;

        //private readonly IEmployeeRepository _employeeRepository;
        //private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public EmployeeController(IUintOfWork uintOfWork, IMapper mapper)
        {
            
            _uintOfWork = uintOfWork;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string Searchvalue)
        {
            IEnumerable<Employee> Employees;
          
            if (string.IsNullOrEmpty(Searchvalue))
                 Employees = await _uintOfWork.EmployeeRepository.GetAllAsync();                     
            else            
                Employees = _uintOfWork.EmployeeRepository.search(Searchvalue);                     
            var mappingEmployee = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeViewModel>>(Employees);
            return View(mappingEmployee);

        }
     
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments= await _uintOfWork.DepartmentRepository.GetAllAsync();
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel employeeVM)
        {
            if (ModelState.IsValid)
            {
                if(employeeVM.Image is not null)
                    employeeVM.ImageName = DocmentSetting.UploadFile(employeeVM.Image,"Images");
                var MmappingEmployee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                await _uintOfWork.EmployeeRepository.AddAsync(MmappingEmployee);
                await _uintOfWork.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employeeVM);

        }
        public async Task<IActionResult> Details(int? id , string nameview= "Details")
        {
            if (id is null)
                return BadRequest();
            var employee = await _uintOfWork.EmployeeRepository.GetbyidAsync(id.Value);
            var mappingEmploee = _mapper.Map<Employee, EmployeeViewModel>(employee);
            if (employee is null)
                return NotFound();
            return View(nameview,mappingEmploee);

        }
        public async Task<IActionResult> Delete(int? id )
        {
           
            
            return await Details(id, "Delete");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(EmployeeViewModel employeeVM,[FromRoute]int id  ) 
        {
            var mappingEmployee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
            if (id != mappingEmployee.id)
                return BadRequest();

            try
            {
                _uintOfWork.EmployeeRepository.Delete(mappingEmployee);
                var result = await _uintOfWork.CompleteAsync();
                if (result > 0 && employeeVM.ImageName is not null)
                {
                    DocmentSetting.deleteFile(employeeVM.ImageName, "Images");
                }
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex) 
            {
                ModelState.AddModelError(string.Empty,ex.Message);

            }
            return View(employeeVM);
           
            

        }
        public async Task<IActionResult> Edit(int? id) 
        {
            ViewBag.Departments =await  _uintOfWork.DepartmentRepository.GetAllAsync();
            return await Details(id, "Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( EmployeeViewModel employeeVM,[FromRoute]int id)
        {

            if (id != employeeVM.id)
                return BadRequest();
            if (ModelState.IsValid) 
            {
                try
                {
                    if (employeeVM.Image is not null)
                        employeeVM.ImageName = DocmentSetting.UploadFile(employeeVM.Image, "Images");
                    var mappingEmployee = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                    _uintOfWork.EmployeeRepository.Update(mappingEmployee);
                     await _uintOfWork.CompleteAsync();
                 
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                }

            }
            return View(employeeVM);
            
        }
    }
}
