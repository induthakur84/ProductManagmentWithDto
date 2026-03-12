using Microsoft.EntityFrameworkCore;
using ProductManagmentWithDto.Model;

namespace ProductManagmentWithDto
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        //main domain model name
        public DbSet<Product> Products { get; set; }
    }
}
