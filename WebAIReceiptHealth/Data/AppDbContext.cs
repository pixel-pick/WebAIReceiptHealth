using Microsoft.EntityFrameworkCore;
using WebAIReceiptHealth.Models;

namespace WebAIReceiptHealth.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<ReceiptRecord> ReceiptRecords { get; set; }
    }
}