using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class DoctorPlatformContext : DbContext
    {
        public DoctorPlatformContext(DbContextOptions<DoctorPlatformContext> options) : base(options)
        {
        }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<CheckUp> CheckUps { get; set; }
        public DbSet<CheckUpType> CheckUpTypes { get; set; }
        public DbSet<CheckUpFile> CheckUpFiles { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Illness> Illnesses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseNpgsql(configuration.GetConnectionString("DbConnStr"));
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Prescriptions)
                .WithOne(m => m.Patient)
                .HasForeignKey(m => m.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Patient>()
                .HasMany(p => p.CheckUps)
                .WithOne(c => c.Patient)
                .HasForeignKey(c => c.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.MedicalHistory)
                .WithOne(mh => mh.Patient)
                .HasForeignKey<MedicalHistory>(mh => mh.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Patient>()
                .Property(p => p.Sex)
                .HasMaxLength(1);

            modelBuilder.Entity<Patient>()
                .Property(p => p.Oib)
                .HasMaxLength(11);

            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.Oib)
                .IsUnique();

            // checkup file setup

            modelBuilder.Entity<CheckUpFile>()
                .Property(cf => cf.FileName)
                .HasMaxLength(255);
            modelBuilder.Entity<CheckUpFile>()
                .Property(cf => cf.FilePath)
                .HasMaxLength(255);
            modelBuilder.Entity<CheckUpFile>()
                .Property(cf => cf.FileType)
                .HasMaxLength(50);

            // checkuptype relations
            modelBuilder.Entity<CheckUpType>()
                .HasMany(cut => cut.CheckUps)
                .WithOne(cu => cu.CheckUpType)
                .HasForeignKey(cu => cu.CheckUpTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CheckUpType>()
                .HasData(
                    new CheckUpType { Id = 1, Code = "GP", Name = "Opći tjelesni pregled" },
                    new CheckUpType { Id = 2, Code = "KRV", Name = "Test krvi" },
                    new CheckUpType { Id = 3, Code = "X-RAY", Name = "Rendgensko skeniranje" },
                    new CheckUpType { Id = 4, Code = "CT", Name = "CT sken" },
                    new CheckUpType { Id = 5, Code = "MR", Name = "MRI sken" },
                    new CheckUpType { Id = 6, Code = "ULTRA", Name = "Ultrazvuk" },
                    new CheckUpType { Id = 7, Code = "EKG", Name = "Elektrokardiogram" },
                    new CheckUpType { Id = 8, Code = "ECHO", Name = "Ehokardiogram" },
                    new CheckUpType { Id = 9, Code = "EYE", Name = "Pregled očiju" },
                    new CheckUpType { Id = 10, Code = "DERM", Name = "Dermatološki pregled" },
                    new CheckUpType { Id = 11, Code = "DENTA", Name = "Pregled zuba" },
                    new CheckUpType { Id = 12, Code = "MAMMO", Name = "Mamografija" },
                    new CheckUpType { Id = 13, Code = "NEURO", Name = "Neurološki pregled" }
                );

            // checkup relations
            modelBuilder.Entity<CheckUp>()
                .HasMany(cu => cu.CheckUpFiles)
                .WithOne(cuf => cuf.CheckUp)
                .HasForeignKey(cuf => cuf.CheckUpId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CheckUp>()
                .HasOne(cu => cu.Doctor)
                .WithMany(d => d.CheckUps)
                .HasForeignKey(cu => cu.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // medical history relations
            modelBuilder.Entity<MedicalHistory>()
                .HasMany(mh => mh.Illnesses)
                .WithOne(c => c.MedicalHistory)
                .HasForeignKey(c => c.MedicalHistoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Medication>()
                .HasMany(m => m.Prescriptions)
                .WithOne(p => p.Medication)
                .HasForeignKey(p => p.MedicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Medication>()
                .Property(m => m.TypeOfMedication)
                .HasConversion<int>();

            // prescription relations
            modelBuilder.Entity<Prescription>()
                .HasOne(pr => pr.Patient)
                .WithMany(p => p.Prescriptions)
                .HasForeignKey(pr => pr.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Prescription>()
                .HasOne(pr => pr.Medication)
                .WithMany(m => m.Prescriptions)
                .HasForeignKey(pr => pr.MedicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Doctor)
                .WithMany(d => d.Prescriptions)
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // doctor relations
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.CheckUps)
                .WithOne(c => c.Doctor)
                .HasForeignKey(c => c.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
