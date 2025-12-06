using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QualityControlApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QualityControlApp.Data
{
    public class QualityControlAppContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public QualityControlAppContext(DbContextOptions<QualityControlAppContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Measurements> Measurements { get; set; }

        public override int SaveChanges()
        {
            SetCapturedBy();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetCapturedBy();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void SetCapturedBy()
        {
            var userName = _httpContextAccessor.HttpContext?.User?.Identity?.Name;

            foreach (var entry in ChangeTracker.Entries<Measurements>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CapturedBy = userName ?? "Unknown";
                    entry.Entity.TimestampUtc = DateTime.UtcNow;
                }
            }
        }
    }
}
