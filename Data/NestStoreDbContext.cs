using Microsoft.EntityFrameworkCore;
using NestStore.API.Models;

namespace NestStore.API.Data
{
    public class NestStoreDbContext : DbContext
    {
        public NestStoreDbContext(DbContextOptions<NestStoreDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
