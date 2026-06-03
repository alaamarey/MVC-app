using BLL.Interfaces;
using BLL.Repository;
using BLL.Setting;
using DAL.Context;
using DAL.Models;
using ITIMVCPL.Helper;
using ITIMVCPL.Profiles;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITIMVCPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddDbContext<ITIMVCContext>(options =>
            //options.UseSqlServer("Server=localhost;Database=ITIMVC;Trusted_connection=true;TrustServerCertificat=true"));

            builder.Services.AddDbContext<ITIMVCContext>(options =>
                      options.UseLazyLoadingProxies().UseSqlServer(builder.Configuration.GetConnectionString("ITIMvc")));

            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            //builder.Services.AddScoped<IEmployeeRepository ,EmployeeRepository>();

            builder.Services.AddScoped<IUniteOfWork, UniteOfWork>();
            builder.Services.AddAutoMapper(M => M.AddProfile(new DepartmentProfile()));
            builder.Services.AddAutoMapper(M => M.AddProfile(new ApplicationUserProfile()));
            builder.Services.AddAutoMapper(M => M.AddProfile(new RoleProfilecs()));


            #region Authentication & Autherization

            //builder.Services.AddScoped<UserManager<ApplicationUser>>();
            //builder.Services.AddScoped<RoleManager<IdentityRole>>();
            //builder.Services.AddScoped<SignInManager<ApplicationUser>>();


            //builder.Services.AddIdentity<ApplicationUser, IdentityRole>();
            //    //.AddEntityFrameworkStores<ITIMVCContext>();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                            .AddCookie(options =>
                            {
                                options.LoginPath = "/Account/Login";
                                options.AccessDeniedPath = "/Home/Error";
                            });


            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.Password.RequireLowercase = true;
                option.Password.RequireUppercase = false;
                option.Password.RequireDigit = true;
                option.Password.RequireNonAlphanumeric = false;
                option.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ITIMVCContext>()
              .AddDefaultTokenProviders();


            #endregion



            #region appSetting Email Service

            builder.Services.AddScoped<EmailSetting>();

            builder.Services.Configure<EmailConfigure>(
                builder.Configuration.GetSection("EmailSetting"));
            #endregion



            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");




            app.Run();
        }
    }
}
