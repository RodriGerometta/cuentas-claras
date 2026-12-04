using CuentasClaras.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasClaras.Data
{
    public class AppDbContext : DbContext
    {
        // 1) El constructor: cómo llega la configuración desde afuera
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // 2) Las tablas que EF conoce
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<User> Users => Set<User>();
        public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();

        // 3) Las reglas del esquema — va DENTRO de la clase, como un método más
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // "Para GroupMember, la clave primaria es el PAR (GroupId, UserId)"
            modelBuilder.Entity<GroupMember>()
                .HasKey(m => new { m.GroupId, m.UserId });

            // "Para User, índice ÚNICO en Email" → la BD rechaza repetidos
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            // "Para ExpenseSplit, la clave primaria es el PAR (ExpenseId, UserId)"
            modelBuilder.Entity<ExpenseSplit>()
                .HasKey(es => new { es.ExpenseId, es.UserId });


        }
    }
}
