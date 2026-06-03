using DAL.Configuration;
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Context
{
    public class ITIMVCContext : IdentityDbContext<ApplicationUser>
    {


        public ITIMVCContext(DbContextOptions<ITIMVCContext> options):base(options){}

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=localhost;Database=ITIMVC;Trusted_connection=true;TrustServerCertificat=true");
        //}




        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new ApplicationUserConfiguration());
            base.OnModelCreating(builder);
        }




        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }



    }
}
