using AutoMapper;
using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Data;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public UserController(UserManager<ApplicationUser> userManager,IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index(string Searchvalue)
        {
            if (string.IsNullOrEmpty(Searchvalue))
            {
                var Alluser =  _userManager.Users.Select(u => new UserViewModel()
                {
                    Fname = u.Fname,
                    Lname = u.Lname,
                    Email = u.Email,
                    Id = u.Id,
                    PhoneNumber = u.PhoneNumber,
                    Roles = _userManager.GetRolesAsync(u).Result
                }).ToListAsync().Result;
                return View(Alluser);
            }
            else 
            {
                var user = await _userManager.FindByEmailAsync(Searchvalue);
                if (user is not null)
                {
                    var mappinguser = new UserViewModel()
                    {
                        Fname = user.Fname,
                        Lname = user.Lname,
                        Email = user.Email,
                        Id = user.Id,
                        PhoneNumber = user.PhoneNumber,
                        Roles = _userManager.GetRolesAsync(user).Result
                    };
                    return View(new List<UserViewModel> { mappinguser });
                }
            
            }
            return View();
         
        }
        public async Task<IActionResult> Details(string id, string nameview = "Details")
        {
            if (id is null)
                return BadRequest();
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return NotFound();
            var mappinguser = _mapper.Map<ApplicationUser,UserViewModel>(user);
            return View(nameview, mappinguser);

        }
        public async Task<IActionResult> Edit(string id) 
        {
            return await Details(id, "Edit");

        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserViewModel userViewModel,[FromRoute] string id)
        {
            if (id != userViewModel.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try 
                {
                    var user = await _userManager.FindByIdAsync(id);
                        user.PhoneNumber =userViewModel.PhoneNumber;
                        user.Lname = userViewModel.Lname;
                        user.Fname = userViewModel.Fname;
                        await _userManager.UpdateAsync(user);
                    return RedirectToAction(nameof(Index));
                }  catch(Exception ex) 
                {
                    ModelState.AddModelError(string.Empty, ex.Message);

                }

            }
            return View(userViewModel);
        }
        public async Task<IActionResult> Delete(string id ) 
        {
            return await Details(id,"Delete");

        }
        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(string Id)
        {
               try
               {
                    var user = await _userManager.FindByIdAsync(Id);
                    await _userManager.DeleteAsync(user);
                    return RedirectToAction(nameof(Index));
                }
                catch(Exception ex) 
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                   return RedirectToAction("Error","Home");
                }            

        }

    }
}
