using Demo.DAL.Models;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        // Register
        #region Register
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel Model)
        {
            if (ModelState.IsValid)//server side vailidation 
            {
                //manual map
                var user = new ApplicationUser()
                {
                    UserName = Model.Email.Split('@')[0],
                    Email = Model.Email,
                    Fname = Model.FName,
                    Lname = Model.LName,
                    IsAgree = Model.IsAgree
                };
                var result = await _userManager.CreateAsync(user, Model.Password);
                if (result.Succeeded)
                    return RedirectToAction(nameof(Login));
                else
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(Model);
        } 
        #endregion
       
        // Login
        public IActionResult Login() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model) 
        {
            if (ModelState.IsValid) 
            {
                var User=await _userManager.FindByEmailAsync(model.Email);
                if(User is not null) 
                {
                    //login
                    var flag=await _userManager.CheckPasswordAsync(User, model.Password);
                    if (flag) 
                    {
                        //login
    //generat token => PasswordSignInAsync
    //التوكن (Token)
    //هو رمز مشفر يُستخدم للتحقق من هوية المستخدمين أو لتنفيذ عمليات معينة مثل إعادة تعيين كلمة المرور أو تأكيد البريد الإلكتروني.
                        var Result = await _signInManager.PasswordSignInAsync(User, model.Password, model.RememberMe, false);
                        if (Result.Succeeded) 
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                    else 
                    {
                        ModelState.AddModelError(string.Empty, "Incorrect Password");
                    }
                
                }
                else 
                {
                    ModelState.AddModelError(string.Empty,"Email is not Exsits");

                }
            }
            return View(model);
        }

        // Sign out
        // ForgetPassword
        // Resetpassword
    }
}
