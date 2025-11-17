using Domain.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Database
{
    public class TestAppContext:DbContext
    {
        public TestAppContext(DbContextOptions opts):base(opts) { }

        public DbSet<StoredTransaction> TransactionsTable { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StoredTransaction>().HasKey(t=>t.transId);
        }
    }
}
