using Ecommerce.Entity;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Dao;
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
       
}
    public DbSet<Product> Product { get; set; }
   



}


