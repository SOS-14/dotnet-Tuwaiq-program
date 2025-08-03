using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using T.Hlpers.Enums;

namespace T.Models
{
    public class HosbitalContext : IdentityDbContext<AppUser>
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> appointments { get; set; }

        public HosbitalContext(DbContextOptions options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Start configuration for Doctor 
            modelBuilder.Entity<Doctor>(Entity =>
                {
                    Entity.HasKey(e => e.Id);
                    Entity.ToTable("Doctor");
                }
                );


            modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, FirstName = "John", LastName = "Doe", Specialty = Hlpers.Enums.Specialties.Dentist },
                new Doctor { Id = 2, FirstName = "Jane", LastName = "Smith", Specialty = Hlpers.Enums.Specialties.General }
            );
            // END configuration for Doctor 





            // Start configuration for patient
            modelBuilder.Entity<Patient>(Entity =>
            {
                Entity.HasKey(e => e.Id);
                Entity.ToTable("Patient");
            });


            modelBuilder.Entity<Patient>().HasData(
        new Patient { Id = 1, FirstName = "Alice", LastName = "Brown", Email = "alice@example.com", PhoneNumber = "1234567890", DateOfBirth = new DateTime(1980, 5, 15), Gender = Genders.Female },
            new Patient { Id = 2, FirstName = "Bob", LastName = "Johnson", Email = "bob@example.com", PhoneNumber = "0987654321", DateOfBirth = new DateTime(1990, 8, 22), Gender = Genders.Male }
            );

            // END configuration for patient





            // Start configuration for Appotiement 

            modelBuilder.Entity<Appointment>(entity =>
           {
               entity.HasKey(e => e.Id);
               entity.ToTable("Appointment");

               entity.HasOne(a => a.Patient)
                     .WithMany(p => p.Appointments)
                     .HasForeignKey(a => a.PatientId)
                     .OnDelete(DeleteBehavior.SetNull);

               entity.HasOne(a => a.Doctor)
                     .WithMany(d => d.Appointments)
                     .HasForeignKey(a => a.DoctorId)
                     .OnDelete(DeleteBehavior.SetNull);

               entity.Property(e => e.CreatedAt)
                     .ValueGeneratedOnAdd();
           });


            // Seed Appointments
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    Id = 1,
                    PatientId = 1,
                    DoctorId = 1,
                    AppointmentDate = new DateTime(2025, 4, 5, 10, 0, 0),
                    Status = Statuses.Cancelled,
                    CreatedAt = DateTime.Now
                },
                new Appointment
                {
                    Id = 2,
                    PatientId = 2,
                    DoctorId = 2,
                    AppointmentDate = new DateTime(2025, 4, 6, 14, 30, 0),
                    Status = Statuses.Scheduled,
                    CreatedAt = DateTime.Now
                }
            );
            // END configuration for Appotiement 

            // rename Identity tables
            modelBuilder.Entity<AppUser>(b => b.ToTable("Users"));
            modelBuilder.Entity<IdentityRole>(b => b.ToTable("Roles"));
            modelBuilder.Entity<IdentityRoleClaim<string>>(b => b.ToTable("RoleClaims"));
            modelBuilder.Entity<IdentityUserClaim<string>>(b => b.ToTable("UserClaims"));
            modelBuilder.Entity<IdentityUserRole<string>>(b => b.ToTable("UserRoles"));
            modelBuilder.Entity<IdentityUserToken<string>>(b => b.ToTable("UserTokens"));
            modelBuilder.Entity<IdentityUserLogin<string>>(b => b.ToTable("UserLogins"));


            modelBuilder.Entity<IdentityRole>().HasData(
                    new IdentityRole { Id = "7f04c9e3-ed37-4f63-88cf-b512b6fd61f6", ConcurrencyStamp = "7f04c9e3-ed37-4f63-88cf-b512b6fd61f6", Name = AppRoles.Admin.ToString(), NormalizedName = AppRoles.Admin.ToString().ToUpper() },
                    new IdentityRole { Id = "2c23dff5-efc4-4e34-945f-1a2f29da0231", ConcurrencyStamp = "2c23dff5-efc4-4e34-945f-1a2f29da0231", Name = AppRoles.Receptionist.ToString(), NormalizedName = AppRoles.Receptionist.ToString().ToUpper() },
                    new IdentityRole { Id = "59fa9387-3202-4e97-aa7f-22a107c6e4a1", ConcurrencyStamp = "59fa9387-3202-4e97-aa7f-22a107c6e4a1", Name = AppRoles.Doctor.ToString(), NormalizedName = AppRoles.Doctor.ToString().ToUpper() }
                );


        }


    }
}
