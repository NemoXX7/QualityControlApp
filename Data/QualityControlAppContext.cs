using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QualityControlApp.Models;
using QualityControlApp.Models.Entities;
using System.Data;
using System.Security.Claims;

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

        public DbSet<UserAccount> UserAccounts { get; set; }

        public DbSet<Approvals> Approvals { get; set; }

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

            //Get the logged in user role/s
            var userRoles = _httpContextAccessor.HttpContext?.User?.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList() ?? new List<string>();

            //Check if measurements are being added
            foreach (var entry in ChangeTracker.Entries<Measurements>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CapturedBy = userName ?? "Unknown";
                    entry.Entity.TimestampUtc = DateTime.UtcNow;
                }
            }

            //Check if approvals are being added
            foreach (var entry in ChangeTracker.Entries<Approvals>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CapturedBy = userName ?? "Unknown";
                }

                if (entry.State == EntityState.Modified)
                {

                    string role = userRoles
                        .FirstOrDefault(r => r is "Manager" or "Director" or "CEO");

                    // Don't want to change the hidden values!
                    switch (role)
                    {
                        case "Manager":
                            entry.Property(a => a.DirectorApproved).IsModified = false;
                            entry.Property(a => a.DirectorApproved).CurrentValue =
                                entry.Property(a => a.DirectorApproved).OriginalValue;

                            entry.Property(a => a.CEOApproved).IsModified = false;
                            entry.Property(a => a.CEOApproved).CurrentValue =
                                entry.Property(a => a.CEOApproved).OriginalValue;
                            break;

                        case "Director":
                            entry.Property(a => a.ManagerApproved).IsModified = false;
                            entry.Property(a => a.ManagerApproved).CurrentValue =
                                entry.Property(a => a.ManagerApproved).OriginalValue;

                            entry.Property(a => a.CEOApproved).IsModified = false;
                            entry.Property(a => a.CEOApproved).CurrentValue =
                                entry.Property(a => a.CEOApproved).OriginalValue;
                            break;

                        case "CEO":
                            entry.Property(a => a.ManagerApproved).IsModified = false;
                            entry.Property(a => a.ManagerApproved).CurrentValue =
                                entry.Property(a => a.ManagerApproved).OriginalValue;

                            entry.Property(a => a.DirectorApproved).IsModified = false;
                            entry.Property(a => a.DirectorApproved).CurrentValue =
                                entry.Property(a => a.DirectorApproved).OriginalValue;

                            //Set overall approval to true
                            entry.Property(a => a.Status).CurrentValue = true;

                            break;

                        default:
                            entry.Property(a => a.ManagerApproved).IsModified = false;
                            entry.Property(a => a.ManagerApproved).CurrentValue =
                                entry.Property(a => a.ManagerApproved).OriginalValue;

                            entry.Property(a => a.DirectorApproved).IsModified = false;
                            entry.Property(a => a.DirectorApproved).CurrentValue =
                                entry.Property(a => a.DirectorApproved).OriginalValue;

                            entry.Property(a => a.CEOApproved).IsModified = false;
                            entry.Property(a => a.CEOApproved).CurrentValue =
                                entry.Property(a => a.CEOApproved).OriginalValue;
                            break;
                    }
                }
            }
        }
    }
}
