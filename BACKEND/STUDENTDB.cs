using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.BACKEND
{
    public class STUDENTDB : DbContext
    {
        public STUDENTDB(DbContextOptions<STUDENTDB> options) : base(options)
        {
        }

        public DbSet<Student> student { get; set; }
    }
}
