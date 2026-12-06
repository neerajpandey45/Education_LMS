using Education_Lms.Domain.Entities.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Education_Lms.Infrastructure.Data
{
    public class Education_LmsDbContext:DbContext
    {
        public Education_LmsDbContext(DbContextOptions<Education_LmsDbContext> options) : base(options)
        {

        }
        public DbSet<CountryMaster> CountryMaster { get; set; }
       public  DbSet<UserMaster> UserMaster { get; set; }
        public DbSet<RoleMaster> RoleMaster { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserMaster>(entity =>
            {
                entity.Property(x => x.UserRoleID)
                    .ValueGeneratedOnAdd();
            });
        }
    }
}
