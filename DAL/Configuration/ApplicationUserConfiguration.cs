using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Configuration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> appUser)
        {
            appUser.Property(a => a.Address)
                   .HasColumnType("VARCHAR")
                   .HasMaxLength(30);

            appUser.Property(a => a.Gender)
                    .HasColumnType("varchar")
                    .HasMaxLength(20)
                    .HasConversion<string>();
        }
    }
}
