using Microsoft.EntityFrameworkCore;
using QR_APP.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace QR_APP.DataBase
{
    public class AppBase : DbContext
    {
        public DbSet<Prod> Prod { get; set; }
        public DbSet<Users> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb; Database=Products; Trusted_Connection=True");
            optionsBuilder.UseSqlServer(@"Server=3-304-0\sqlexpress; Database=ProductDB; User id=sa; Password=123; TrustServerCertificate=True;");
        }
    }
}
