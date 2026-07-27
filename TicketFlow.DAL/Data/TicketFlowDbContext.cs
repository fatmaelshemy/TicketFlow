using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TicketFlow.Common.Models;

namespace TicketFlow.DAL.Data
{
    public class TicketFlowDbContext : DbContext
    {
        public TicketFlowDbContext(DbContextOptions<TicketFlowDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure the User entity

            modelBuilder.Entity<User>()
          .HasIndex(u => u.Email)
          .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

        }
    }
}
