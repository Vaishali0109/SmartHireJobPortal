using System;
using Microsoft.EntityFrameworkCore;
using SmartHire.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHire.Infrastructure.DataContext
{
    public class SmartHireDbContext : DbContext
    {
        public SmartHireDbContext(DbContextOptions<SmartHireDbContext> options) : base(options)
        {
        }
        //Represent tables from database
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobSeeker> JobSeekers { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Application> Applications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Job>()
                .HasIndex(j => new { j.Title, j.EmployerID })
                .IsUnique();

            modelBuilder.Entity<Application>()
                .HasIndex(a => new { a.JobID, a.JobSeekerID })
                .IsUnique();

            // Foreign key relationships
            modelBuilder.Entity<Application>()
                .HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Resume)
                .WithMany(r => r.Applications)
                .HasForeignKey(a => a.ResumeID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.JobSeeker)
                .WithMany(js => js.Applications)
                .HasForeignKey(a => a.JobSeekerID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Job>()
                .HasOne(j => j.Employer)
                .WithMany(e => e.Jobs)
                .HasForeignKey(j => j.EmployerID)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade delete for User → Employer/JobSeeker
            modelBuilder.Entity<User>()
                .HasOne(u => u.JobSeeker)
                .WithOne(js => js.User)
                .HasForeignKey<JobSeeker>(js => js.JobSeekerID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Employer)
                .WithOne(e => e.User)
                .HasForeignKey<Employer>(e => e.EmployerID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Employer>()
                .HasMany(e => e.Jobs)
                .WithOne(j => j.Employer)
                .HasForeignKey(j => j.EmployerID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Job>()
                .HasMany(j => j.Applications)
                .WithOne(a => a.Job)
                .HasForeignKey(a => a.JobID)
                .OnDelete(DeleteBehavior.Cascade);



            // Seed data
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleID = "admin", RoleName = "Admin" },
                new Role { RoleID = "employer", RoleName = "Employer" },
                new Role { RoleID = "seeker", RoleName = "JobSeeker" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserID = 1,
                    FullName = "admin",
                    Email = "smarthireportal@gmail.com",
                    PasswordHash = "$2a$11$ylIInnlCymm/MuvD2edM8edH4kxurRdAUQk63JtCVVh8aaUfTnq8.",
                    RoleID = "admin",
                    CreatedAt = new DateTime(2024, 01, 01),
                    IsAproved = true,
                    IsActive = true
                },
                new User
                {
                    UserID = 2,
                    FullName = "Harshitha",
                    Email = "harshitha@gmail.com",
                    PasswordHash = "$2a$11$jDsDeZqBX512nF3JsN3.6uC7I//tDJ4FleKzDF387pS/Im15P8oyG",
                    RoleID = "employer",
                    CreatedAt = new DateTime(2024, 01, 01),
                    IsAproved = true,
                    IsActive = true
                },
                new User
                {
                    UserID = 3,
                    FullName = "Anjani",
                    Email = "anjani@email.com",
                    PasswordHash = "$2a$11$zG5XUdYEmYuM3WB1GD4wDO0QgVlOtP618cL3miyJz2Ev0FUgZEx86",
                    RoleID = "seeker",
                    CreatedAt = new DateTime(2024, 01, 01),
                    IsAproved = true,
                    IsActive = true
                }
            );

            modelBuilder.Entity<JobSeeker>().HasData(
                new JobSeeker
                {
                    JobSeekerID = 3,
                    PhoneNumber = "9876543211",
                    Gender = "Male",
                    LinkedInURL = "https://linkedin.com/in/jobseeker",
                    PortfolioURL = "https://portfolio.com/jobseeker",
                    Experience = 2,
                    Skills = "C#, ASP.NET Core, SQL, React",
                    Education = "B.Tech in Computer Science",
                    Address = "Chennai, India",
                    Bio = "Passionate full-stack developer eager to build scalable applications."
                }
            );


            modelBuilder.Entity<Employer>().HasData(
                new Employer
                {
                    EmployerID = 2,
                    CompanyName = "Tech Innovations Ltd.",
                    Website = "https://techinnovations.com",
                    Designation = "CTO",
                    ContactNumber = "9876543210",
                    Industry = "Information Technology"
                }
            );

            modelBuilder.Entity<Job>().HasData(
                new Job
                {
                    JobID = 1,
                    EmployerID = 2,
                    Title = "Full Stack .NET Developer",
                    Description = "Build and maintain ASP.NET Core web apps; work with EF Core, SQL Server, and REST APIs.",
                    CompanyLocation = "Hyderabad, India",
                    CTC = "₹8–10 LPA",
                    PostedDate = new DateTime(2025, 01, 10),
                    ExpiryDate = new DateTime(2025, 02, 10),
                    Category = "Software Development",
                    IsActive = true,
                },
                new Job
                {
                    JobID = 2,
                    EmployerID = 2,
                    Title = "UI/UX Designer",
                    Description = "Design responsive web and mobile layouts; work with Figma and component libraries.",
                    CompanyLocation = "Remote",
                    CTC = "₹6–8 LPA",
                    PostedDate = new DateTime(2025, 01, 15),
                    ExpiryDate = new DateTime(2025, 02, 28),
                    Category = "Design",
                    IsActive = true,
                },
                new Job
                {
                    JobID = 3,
                    EmployerID = 2,
                    Title = "Data Analyst",
                    Description = "ETL, dashboards, SQL, Power BI; collaborate with product teams.",
                    CompanyLocation = "Bengaluru, India",
                    CTC = "₹7–9 LPA",
                    PostedDate = new DateTime(2025, 01, 20),
                    ExpiryDate = new DateTime(2025, 03, 01),
                    Category = "Data & Analytic",
                    IsActive = true,
                }
            );
            modelBuilder.Entity<Resume>().HasData(
                new Resume
                {
                    ResumeID = 1,
                    UserID = 3,
                    CoverLetter = "Resume",
                    FilePath = "https://cloudresumes.blob.core.windows.net/resumes/60f25883-2df9-47c4-a420-892ffad98286.pdf",
                    UploadedOn = new DateTime(2025, 01, 25),

                }
            );
        }
    }
}
