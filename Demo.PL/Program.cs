using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Contexts;
using Demo.DAL.Models;
using Demo.PL.MappingProfiles;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Demo.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.GetConnectionString("DefaultConnection");

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<MVCProjecrDbContext>
                (option =>
                {
                    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                }
                );
            //builder.Services.AddScoped<IDepartmentRepository , DepartmentRepository>();
            //builder.Services.AddScoped<IEmployeeRepository   , EmployeeRepository>();
            builder.Services.AddScoped<IUintOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(M=>M.AddProfile(new EmployeeProfile()));
            builder.Services.AddAutoMapper(m => m.AddProfile(new DepartmentProfile()));
            builder.Services.AddAutoMapper(m => m.AddProfile(new UserProfile()));

            //add servies usermanger && Sign in manger && Role manger
            
    
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>
            (
                Options =>
                {
                    Options.Password.RequireNonAlphanumeric = true;// @  # $
                    Options.Password.RequireDigit = true;//123
                    Options.Password.RequireLowercase = true;
                    Options.Password.RequireUppercase = true;
                    //P@ssw0rd
                    //pa$$w0rd

                }
            )
                .AddEntityFrameworkStores<MVCProjecrDbContext>()   // => bll classes interface and repositry
                .AddDefaultTokenProviders();// create token 
            ///////////////////////////////////////////////////////////////////////////
            //builder.Services.AddScoped<UserManager<ApplicationUser>>();
            //builder.Services.AddScoped<SignInManager<ApplicationUser>>();
            //builder.Services.AddScoped<RoleManager<ApplicationUser>>();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(
                Options => 
                {
                    Options.LoginPath ="Account/Login";
                    Options.AccessDeniedPath ="Home/Error";                 
                }

                );
            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
