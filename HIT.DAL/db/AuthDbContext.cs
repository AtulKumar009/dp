using HIT.DAL.Models;
using HIT.DAL.Models.ApplyLeave;
using HIT.DAL.Models.Attendance;
using HIT.DAL.Models.Company;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.Policy;
using HIT.DAL.Models.Salary;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Models.ShiftRelations;
using HIT.DAL.Repositories.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HIT.DAL.db
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // 🔐 Auth
        public DbSet<User> Users { get; set; }
        public DbSet<OTPLog> OTPLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<UserTrial> UserTrials { get; set; }
        public DbSet<Permission> Permissions { get; set; }

        // 👨‍💼 Employees
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeLogin> EmployeeLogins { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<WorkLocation> WorkLocations { get; set; }

        // 💸 Payroll
        public DbSet<PaySchedule> PaySchedules { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<DepartmentShift> DepartmentShifts { get; set; }
        public DbSet<SalaryDetails> SalaryDetails { get; set; }

        // 🧠 Phase 2: Salary Config Tables
        public DbSet<OrgComponentConfig> OrgComponentConfigs { get; set; }
        public DbSet<OrgPayrollSetting> OrgPayrollSettings { get; set; }


        public DbSet<EmployeeAttendance>  Attendance { get; set; }
        public DbSet<EmployeePersonalDetails> EmployeePersonalDetails { get; set; }

        public DbSet<CompanyMaster> CompanyMasters { get; set; }
        public DbSet<HIT.DAL.Models.ApplyLeave.EmployeeLeaveMaster> EmployeeLeaves { get; set; }
        public DbSet<HIT.DAL.Models.RoleListMaster.EmployeeRoleMapping> EmployeeRoleMappings { get; set; }
        public DbSet<HIT.DAL.Models.RoleListMaster.RoleList> RoleLists { get; set; }

        public DbSet<EmployeeLeaveAllocation> EmployeeLeaveAllocations { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔐 User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.EmailOrPhone).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired();
                entity.Property(u => u.IsVerified).HasDefaultValue(false);
                entity.Property(u => u.CreatedAt).IsRequired();
            });
            modelBuilder.Entity<HIT.DAL.Models.ApplyLeave.EmployeeLeaveMaster>(entity =>
            {
                entity.HasKey(e => e.ApplyLeaveId);

                entity.Property(e => e.EmployeeId).IsRequired();
                entity.Property(e => e.CompanyId).IsRequired();
                entity.Property(e => e.LeaveTypeId).IsRequired();
                entity.Property(e => e.FromDate).IsRequired();
                entity.Property(e => e.ToDate).IsRequired();
                entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SubmittedBy).IsRequired();
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedOn).IsRequired(false);

                // 🔐 Optional: Add foreign keys if Employee, Company, LeaveType tables exist
                entity.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey(e => e.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<CompanyMaster>()
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<LeaveTypeMaster>()
                      .WithMany()
                      .HasForeignKey(e => e.LeaveTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey(e => e.SubmittedBy)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Employee>()
                      .WithMany()
                      .HasForeignKey(e => e.ApprovedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<HIT.DAL.Models.RoleListMaster.RoleList>(entity =>
            {
                entity.HasKey(e => e.RoleID);

                entity.Property(e => e.RoleName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Description)
                      .HasMaxLength(250);

                entity.Property(e => e.CompanyId)
                      .IsRequired();

                entity.Property(e => e.CreatedBy)
                      .IsRequired()
                      .HasMaxLength(100);

                // Optional: Enforce unique role per company
                entity.HasIndex(e => new { e.RoleName, e.CompanyId })
                      .IsUnique()
                      .HasDatabaseName("UQ_RoleName_PerCompany");
            });

            modelBuilder.Entity<UserTrial>(entity =>
            {
                entity.HasKey(ut => ut.TrialId);
                entity.Property(ut => ut.UserId).IsRequired();
                entity.Property(ut => ut.TrialStart).IsRequired();
                entity.Property(ut => ut.TrialEnd).IsRequired();
            });

            // Optional: further config
            modelBuilder.Entity<EmployeeLeaveAllocation>(entity =>
            {
                entity.HasKey(e => e.AllocationId);
                entity.Property(e => e.TotalLeavesAllocated).IsRequired();
                entity.Property(e => e.LeavesTaken).IsRequired();
                entity.Property(e => e.LeavesRemaining).IsRequired();
                entity.Property(e => e.Year).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedOn).IsRequired();
            });

            // 👨‍💼 Employee
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.WorkEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MobileNumber).HasMaxLength(20);
                entity.Property(e => e.Gender).HasMaxLength(10);
            });
            modelBuilder.Entity<HIT.DAL.Models.RoleListMaster.EmployeeRoleMapping>(entity =>
            {
                entity.HasKey(e => e.EmployeeRoleMappingId);

                entity.Property(e => e.EmployeeId).IsRequired();
                entity.Property(e => e.EmployeeName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.RoleId).IsRequired();
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CompanyId).IsRequired();
                entity.Property(e => e.AssignedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.AssignedBy).IsRequired().HasMaxLength(100);

                // Optional: enforce uniqueness per Employee-Role-Company
                entity.HasIndex(e => new { e.EmployeeId, e.RoleId, e.CompanyId })
                      .IsUnique()
                      .HasDatabaseName("UQ_EmployeeRoleMapping");

                // Optional: you can add foreign keys if Employee and Role tables exist
                // entity.HasOne<Employee>().WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Restrict);
                // entity.HasOne<RoleList>().WithMany().HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EmployeeLogin>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<WorkLocation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<PaySchedule>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Shift>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ShiftName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ShiftStart).IsRequired();
                entity.Property(e => e.ShiftEnd).IsRequired();
                entity.Property(e => e.IsShiftMarginEnabled);
                entity.Property(e => e.MarginBeforeShift);
                entity.Property(e => e.MarginAfterShift);
                entity.Property(e => e.IsCoreHoursEnabled);
                entity.Property(e => e.CoreStart);
                entity.Property(e => e.CoreEnd);
                entity.Property(e => e.IsWeekendBasedOnLocation);
                entity.Property(e => e.HasShiftAllowance);
                entity.Property(e => e.ShiftAllowanceAmount).HasPrecision(18, 2);
            });

            modelBuilder.Entity<DepartmentShift>(entity =>
            {
                entity.HasKey(ds => new { ds.ShiftId, ds.DepartmentId });

                entity.HasOne(ds => ds.Shift)
                      .WithMany(s => s.DepartmentShifts)
                      .HasForeignKey(ds => ds.ShiftId);

                entity.HasOne(ds => ds.Department)
                      .WithMany()
                      .HasForeignKey(ds => ds.DepartmentId);
            });

            modelBuilder.Entity<SalaryDetails>(entity =>
            {
                entity.HasKey(e => e.SalaryId);

                // Earnings
                entity.Property(e => e.BasicSalary).HasPrecision(18, 2);
                entity.Property(e => e.HRA).HasPrecision(18, 2);
                entity.Property(e => e.ConveyanceAllowance).HasPrecision(18, 2);
                entity.Property(e => e.FixedAllowance).HasPrecision(18, 2);
                entity.Property(e => e.Bonus).HasPrecision(18, 2);
                entity.Property(e => e.Arrears).HasPrecision(18, 2);
                entity.Property(e => e.OvertimeHours).HasPrecision(18, 2);
                entity.Property(e => e.OvertimeRate).HasPrecision(18, 2);
                entity.Property(e => e.OvertimeAmount).HasPrecision(18, 2);
                entity.Property(e => e.LeaveEncashment).HasPrecision(18, 2);
                entity.Property(e => e.SpecialAllowance).HasPrecision(18, 2);

                // Deductions
                entity.Property(e => e.PFEmployee).HasPrecision(18, 2);
                entity.Property(e => e.ESICEmployee).HasPrecision(18, 2);
                entity.Property(e => e.ProfessionalTax).HasPrecision(18, 2);
                entity.Property(e => e.TDS).HasPrecision(18, 2);
                entity.Property(e => e.LoanRepayment).HasPrecision(18, 2);
                entity.Property(e => e.OtherDeductions).HasPrecision(18, 2);

                // Calculated
                entity.Property(e => e.GrossEarnings).HasPrecision(18, 2);
                entity.Property(e => e.TotalDeductions).HasPrecision(18, 2);
                entity.Property(e => e.NetSalary).HasPrecision(18, 2);
                entity.Property(e => e.CTC).HasPrecision(18, 2);

                // Meta
                entity.Property(e => e.PaymentDate);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });


            // 🧩 Salary Component Config
            modelBuilder.Entity<OrgComponentConfig>(entity =>
            {
                entity.HasKey(c => c.ComponentConfigId);
                entity.Property(c => c.ComponentName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.IsEnabled).IsRequired();
                entity.Property(c => c.CalculationType).IsRequired();
                entity.Property(c => c.FixedAmount).HasPrecision(18, 2);
                entity.Property(c => c.PercentageValue).HasPrecision(5, 2);
            });

            modelBuilder.Entity<OrgPayrollSetting>(entity =>
            {
                entity.HasKey(s => s.OrgId);
                entity.Property(s => s.IsFactoryActEnabled).HasDefaultValue(false);
                entity.Property(s => s.OvertimeMultiplier).HasPrecision(5, 2).HasDefaultValue(2.0m);
                entity.Property(s => s.SalaryFactor).HasPrecision(5, 2);
            });

            // 📎 EmployeePersonalDetails ➕ FK to Employee
modelBuilder.Entity<EmployeePersonalDetails>(entity =>
{
    entity.HasKey(e => e.EmployeePersonalDetailsId);

    entity.Property(e => e.FatherName).HasMaxLength(100);
    entity.Property(e => e.PAN).HasMaxLength(20);
    entity.Property(e => e.PersonalEmailAddress).HasMaxLength(100);
    entity.Property(e => e.AddressLine1).HasMaxLength(200);
    entity.Property(e => e.AddressLine2).HasMaxLength(200);
    entity.Property(e => e.City).HasMaxLength(100);
    entity.Property(e => e.State).HasMaxLength(100);
    entity.Property(e => e.PINCode).HasMaxLength(10);

   
});




            // Configure CompanyMaster entity if needed
            modelBuilder.Entity<CompanyMaster>(entity =>
            {
                entity.HasKey(e => e.CompanyId);
                entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.CompanyCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.CreatedBy).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Optional: Add indexes
                entity.HasIndex(e => e.CompanyCode).IsUnique();
            });
        }

       

        
        
    }
}
