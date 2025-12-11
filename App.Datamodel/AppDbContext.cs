using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Datamodel
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                //Jhavie
                //optionsBuilder.UseSqlServer("Server=LAPTOP-FSDTTOV0\\SQLEXPRESS;Database=Finals_Proj;" +
                    //"Integrated Security=SSPI;TrustServerCertificate=true");
                //Cy
                    optionsBuilder.UseSqlServer("Server=DESKTOP-0VPF7NL;" + "Database=Finals_Proj;" +
                "UID=CyrusPennT.Cabrera;PWD=cypenn2001;" +
                "TrustServerCertificate=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Category> Categories { get; set; }


    }
}
