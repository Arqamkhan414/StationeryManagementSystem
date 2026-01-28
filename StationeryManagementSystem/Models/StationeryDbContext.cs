using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using StationeryManagementSystem.Models;

namespace StationeryManagementSystem.Models
{
    public partial class StationeryDbContext : DbContext
    {
        private readonly ILogger<StationeryDbContext>? _logger;

        public StationeryDbContext()
        {
        }

        public StationeryDbContext(DbContextOptions<StationeryDbContext> options)
            : base(options)
        {
        }

        public StationeryDbContext(DbContextOptions<StationeryDbContext> options, ILogger<StationeryDbContext> logger)
            : base(options)
        {
            _logger = logger;
        }

        public virtual DbSet<Employee> Employees { get; set; } = null!;
        public virtual DbSet<RoleThreshold> RoleThresholds { get; set; } = null!;
        public virtual DbSet<StationeryItem> StationeryItems { get; set; } = null!;
        public virtual DbSet<StationeryRequest> StationeryRequests { get; set; } = null!;
        public virtual DbSet<RequestItem> RequestItems { get; set; } = null!;
        public virtual DbSet<Notification> Notifications { get; set; } = null!;

        /// <summary>
        /// Override SaveChangesAsync to log all database errors with detailed information
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // ✅ LOG: Before save
                _logger?.LogDebug($"[DbContext] Saving changes. Entries: {ChangeTracker.Entries().Count()}");

                var entries = ChangeTracker.Entries().ToList();
                foreach (var entry in entries)
                {
                    _logger?.LogDebug(
                        $"[DbContext] {entry.Entity.GetType().Name} | " +
                        $"State: {entry.State} | " +
                        $"Key: {GetKeyValues(entry)}");
                }

                // ✅ Call base method
                var result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

                // ✅ LOG: Success
                _logger?.LogInformation($"[DbContext] ✅ SaveChangesAsync successful. Rows affected: {result}");
                
                return result;
            }
            catch (DbUpdateException dbEx)
            {
                // ✅ LOG: Database error with full details
                _logger?.LogError(dbEx,
                    $"[DbContext] ❌ DbUpdateException - Database Update Failed\n" +
                    $"Exception Message: {dbEx.Message}\n" +
                    $"Inner Exception: {dbEx.InnerException?.Message}\n" +
                    $"SQL Exception: {GetSqlException(dbEx)}\n" +
                    $"Inner SQL Exception: {GetInnerSqlException(dbEx)}");

                // ✅ LOG: All entities involved in the error
                var entries = ChangeTracker.Entries().ToList();
                foreach (var entry in entries)
                {
                    try
                    {
                        _logger?.LogError(
                            $"[DbContext] Entity in Error State:\n" +
                            $"  Type: {entry.Entity.GetType().Name}\n" +
                            $"  State: {entry.State}\n" +
                            $"  Key: {GetKeyValues(entry)}\n" +
                            $"  Properties:\n{GetPropertyValues(entry)}");
                    }
                    catch (Exception logEx)
                    {
                        _logger?.LogError($"[DbContext] Error logging entity details: {logEx.Message}");
                    }
                }

                // ✅ LOG: Full exception stack trace
                _logger?.LogError(dbEx, $"[DbContext] Full Stack Trace for debugging:\n{dbEx.StackTrace}");

                throw;
            }
            catch (Exception ex)
            {
                // ✅ LOG: Any other exception (including concurrency)
                if (ex is DbUpdateConcurrencyException concEx)
                {
                    _logger?.LogError(concEx,
                        $"[DbContext] ❌ DbUpdateConcurrencyException - Concurrency Error\n" +
                        $"Exception: {concEx.Message}\n" +
                        $"Affected Entries: {concEx.Entries.Count}");

                    foreach (var entry in concEx.Entries)
                    {
                        _logger?.LogError(
                            $"[DbContext] Concurrency Conflict:\n" +
                            $"  Type: {entry.Entity.GetType().Name}\n" +
                            $"  Key: {GetKeyValues(entry)}\n" +
                            $"  Current Values: {GetPropertyValues(entry)}");
                    }
                }
                else
                {
                    // General exception
                    _logger?.LogError(ex,
                        $"[DbContext] ❌ UNEXPECTED ERROR in SaveChangesAsync\n" +
                        $"Exception Type: {ex.GetType().FullName}\n" +
                        $"Message: {ex.Message}\n" +
                        $"Stack Trace: {ex.StackTrace}\n" +
                        $"Inner Exception: {ex.InnerException?.Message}");
                }

                throw;
            }
        }

        /// <summary>
        /// Helper method to extract key values from an entity entry
        /// </summary>
        private string GetKeyValues(EntityEntry entry)
        {
            try
            {
                var key = entry.Metadata.FindPrimaryKey();
                if (key == null)
                    return "No key";

                var values = key.Properties
                    .Select(p => $"{p.Name}={entry.CurrentValues[p.Name]}")
                    .ToList();

                return string.Join(", ", values);
            }
            catch
            {
                return "Key retrieval failed";
            }
        }

        /// <summary>
        /// Helper method to get all property values for logging
        /// </summary>
        private string GetPropertyValues(EntityEntry entry)
        {
            try
            {
                var properties = entry.Properties
                    .Select(p =>
                    {
                        var currentValue = entry.State == EntityState.Deleted 
                            ? p.OriginalValue 
                            : p.CurrentValue;
                        return $"    {p.Metadata.Name}: {currentValue ?? "NULL"}";
                    })
                    .ToList();

                return string.Join("\n", properties);
            }
            catch
            {
                return "Property retrieval failed";
            }
        }

        /// <summary>
        /// Extract SQL Server specific error details
        /// </summary>
        private string GetSqlException(DbUpdateException dbEx)
        {
            try
            {
                var innerEx = dbEx.InnerException;
                while (innerEx != null)
                {
                    if (innerEx.GetType().Name == "SqlException")
                    {
                        var errorNumber = innerEx.GetType()
                            .GetProperty("Number")?.GetValue(innerEx);
                        var errorMessage = innerEx.Message;
                        
                        return $"SqlException #{errorNumber}: {errorMessage}";
                    }
                    innerEx = innerEx.InnerException;
                }
                return "No SQL exception found";
            }
            catch
            {
                return "SQL exception extraction failed";
            }
        }

        /// <summary>
        /// Recursively find innermost SQL exception
        /// </summary>
        private string GetInnerSqlException(DbUpdateException dbEx)
        {
            try
            {
                var innermost = dbEx.InnerException;
                while (innermost?.InnerException != null)
                {
                    innermost = innermost.InnerException;
                }

                return innermost?.Message ?? "No inner exception";
            }
            catch
            {
                return "Inner exception extraction failed";
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.EmployeeNo).HasName("PK_Users");

                entity.Property(e => e.EmployeeNo)
                    .ValueGeneratedNever()
                    .HasColumnName("EmployeeNo");

                // Email: NVARCHAR(256) NOT NULL, with UNIQUE constraint
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(256)
                    .HasColumnName("Email")
                    .HasColumnType("nvarchar(256)");

                // Name: NVARCHAR(100) NOT NULL
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Name")
                    .HasColumnType("nvarchar(100)");

                // Role: NVARCHAR(50) NOT NULL with default 'Employee'
                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Role")
                    .HasColumnType("nvarchar(50)")
                    .HasDefaultValue("Employee");

                // PasswordHash: NVARCHAR(512) NOT NULL
                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(512)
                    .HasColumnName("PasswordHash")
                    .HasColumnType("nvarchar(512)");

                // SuperiorEmployeeNo: INT nullable with default NULL (not 0)
                entity.Property(e => e.SuperiorEmployeeNo)
                    .HasColumnName("SuperiorEmployeeNo")
                    .HasColumnType("int")
                    .HasDefaultValue(null);

                // IsActive: BIT with default 1 (true)
                entity.Property(e => e.IsActive)
                    .HasColumnName("IsActive")
                    .HasColumnType("bit")
                    .HasDefaultValue(true);

                // CreatedAt: DATETIME2 NOT NULL with default GETDATE()
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasColumnName("CreatedAt")
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("GETDATE()");

                // Unique index on Email
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                // ✅ FIXED: Self-referencing foreign key with proper cascade behavior
                // SuperiorEmployeeNo references EmployeeNo of another Employee
                // ON DELETE SET NULL: If superior is deleted, set reference to NULL
                // ON UPDATE CASCADE: If EmployeeNo changes, update all references
                entity.HasOne(e => e.Superior)
                    .WithMany()
                    .HasForeignKey(e => e.SuperiorEmployeeNo)
                    .HasConstraintName("FK_Users_Superior")
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<RoleThreshold>(entity =>
            {
                entity.ToTable("RoleThresholds");

                entity.HasKey(e => e.ThresholdId);

                entity.HasIndex(e => e.Role).IsUnique();

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.MaxAmount)
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("getdate()");
            });

            modelBuilder.Entity<StationeryItem>(entity =>
            {
                entity.ToTable("StationeryItems");

                entity.HasKey(e => e.ItemId);

                entity.Property(e => e.ItemName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Category)
                    .HasMaxLength(50);

                entity.Property(e => e.AvailableQuantity)
                    .HasDefaultValue(0);

                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);
            });

            modelBuilder.Entity<StationeryRequest>(entity =>
            {
                entity.ToTable("StationeryRequests");

                entity.HasKey(e => e.RequestId);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("getdate()");

                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(10, 2)");

                entity.Property(e => e.RejectionReason)
                    .HasMaxLength(500);

                // ✅ NEW COLUMNS FOR CANCELLATION & WITHDRAWAL
                entity.Property(e => e.WithdrawnAt)
                    .HasColumnType("datetime2");

                entity.Property(e => e.CancellationRequestedAt)
                    .HasColumnType("datetime2");

                entity.Property(e => e.CancelledAt)
                    .HasColumnType("datetime2");

                entity.Property(e => e.CancelledByEmployeeNo);

                entity.Property(e => e.CancellationReason)
                    .HasMaxLength(500);

                // Foreign keys
                entity.HasOne(r => r.Requester)
                    .WithMany()
                    .HasForeignKey(r => r.EmployeeNo)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(r => r.ApprovedByEmployeeNo)
                    .OnDelete(DeleteBehavior.Restrict);

                // ✅ NEW: FK for CancelledBy
                entity.HasOne(r => r.CancelledBy)
                    .WithMany()
                    .HasForeignKey(r => r.CancelledByEmployeeNo)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.RequestItems)
                    .WithOne(ri => ri.Request)
                    .HasForeignKey(ri => ri.RequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RequestItem>(entity =>
            {
                entity.ToTable("RequestItems");

                entity.HasKey(e => e.RequestItemId);

                entity.Property(e => e.QuantityRequested)
                    .IsRequired();

                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(10, 2)");
            });

            // ✅ FIXED Notification Mapping (SIMPLE & SAFE)
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.ToTable("Notifications");

                entity.HasKey(e => e.NotificationId);

                entity.Property(e => e.EmployeeNo)
                    .IsRequired();

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.IsRead)
                    .HasDefaultValue(false);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("getdate()");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
