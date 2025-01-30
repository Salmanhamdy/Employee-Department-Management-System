using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        
        private readonly IUintOfWork _uintOfWork;

        //private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentController( /*IDepartmentRepository departmentRepository*/ IUintOfWork uintOfWork,IMapper mapper)
        {
            _uintOfWork = uintOfWork;
            //    _departmentRepository= departmentRepository;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var department=await _uintOfWork.DepartmentRepository.GetAllAsync();
            var MappingDepartment = _mapper.Map<IEnumerable<Department>, IEnumerable<DepartmentViewModel>>(department);
            return View(MappingDepartment);
        }


        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel departmentVM)
        {
            if (ModelState.IsValid) 
            {
                var MappingDepartment = _mapper.Map<DepartmentViewModel, Department>(departmentVM);
                   await _uintOfWork.DepartmentRepository.AddAsync(MappingDepartment);
                int result =await _uintOfWork.CompleteAsync();
                if (result > 0) 
                {
                    TempData["message"] = "Departemnt Is Created";
                  

                }
                return RedirectToAction(nameof(Index));
            }
            return View(departmentVM);
        }
        public async Task<IActionResult> Details(int? id ,string nameview= "Details")
        {
            if (id is null)
                return BadRequest();
            var department =await _uintOfWork.DepartmentRepository.GetbyidAsync(id.Value);
            var MappingDepartment = _mapper.Map<Department, DepartmentViewModel>(department);
            if (department is null)
                return NotFound();
            return View(nameview,MappingDepartment);


        }
        public async Task<IActionResult> Edit(int?id)
        {
            //if (id is null)
            //    return BadRequest();
            //var department =_uintOfWork.DepartmentRepositoryGetbyid(id.Value);
            //if (department is null)
            //    return NotFound();

            //return View(department);

            return await Details(id,"Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]// بتمنع اي حد من برا توصل ليها 
        public async Task<IActionResult> Edit(DepartmentViewModel departmentVM,[FromRoute]int id)
        {
            var Mappingdepartment = _mapper.Map<DepartmentViewModel, Department>(departmentVM);
            if (id != Mappingdepartment.Id)
                return BadRequest();
            if (ModelState.IsValid) 
            {
                try 
                {
                   _uintOfWork.DepartmentRepository.Update(Mappingdepartment);
                   await _uintOfWork.CompleteAsync();
                     return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    //1 logException
                    /////////////////////////////////////////////////////////////
                    //2 form
                    ModelState.AddModelError(string.Empty, ex.Message);   
                }
               
            }
            return View(departmentVM);


        }
        public async Task<IActionResult> Delete(int? id)
        {
            //if (id is null)
            //    return BadRequest();
            //var department =_uintOfWork.DepartmentRepositoryGetbyid(id.Value);
            //if (department is null)
            //    return NotFound();

            return await Details(id,"Delete");   
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(DepartmentViewModel departmentVM, [FromRoute]int id)
        {
            var Mappingdepartment = _mapper.Map<DepartmentViewModel, Department>(departmentVM);
            if (id != Mappingdepartment.Id)
                return BadRequest();            
                try
                {
                   _uintOfWork.DepartmentRepository.Delete(Mappingdepartment);
                 await _uintOfWork.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            return View(departmentVM);

        }






    }
}
