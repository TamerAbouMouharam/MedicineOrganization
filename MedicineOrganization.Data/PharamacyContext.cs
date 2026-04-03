using Microsoft.EntityFrameworkCore;
using MedicineOrganization.Model;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace MedicineOrganization.Data
{
    public class MedicalAppDbContext : DbContext
    {
        public MedicalAppDbContext(DbContextOptions<MedicalAppDbContext> options) : base(options) { }

        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();
        public DbSet<Factory> Factories => Set<Factory>();
        public DbSet<Medicine> Medicines => Set<Medicine>();
        public DbSet<Chemical> Chemicals => Set<Chemical>();
        public DbSet<Compounding> Compoundings => Set<Compounding>();
        public DbSet<PharmacyMedicine> PharmacyMedicines => Set<PharmacyMedicine>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<DoseSchedule> DoseSchedules => Set<DoseSchedule>();
        public DbSet<ObservationSession> ObservationSessions => Set<ObservationSession>();
        public DbSet<Observation> Observations => Set<Observation>();
        public DbSet<SymptomMeasurement> SymptomMeasurements => Set<SymptomMeasurement>();
        public DbSet<SymptomDefinition> SymptomDefinitions => Set<SymptomDefinition>();
        public DbSet<MeasurementDefinition> MeasurementDefinitions => Set<MeasurementDefinition>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Enable PostGIS geography support
            //modelBuilder.UseNetTopologySuite();
            modelBuilder.HasPostgresExtension("postgis");

            // Soft-delete global filters
            modelBuilder.Entity<DoseSchedule>().HasQueryFilter(p => !p.Deleted);
            modelBuilder.Entity<Prescription>().HasQueryFilter(p => !p.Deleted);

            // One-to-One: Account <-> Pharmacy
            modelBuilder.Entity<Pharmacy>()
                .HasOne(p => p.Account)
                .WithOne(a => a.Pharmacy)
                .HasForeignKey<Pharmacy>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-One: Account <-> Patient
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Account)
                .WithOne(a => a.Patient)
                .HasForeignKey<Patient>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Junction: Medicine <-> Chemical
            modelBuilder.Entity<Compounding>()
                .HasOne(c => c.Medicine).WithMany(m => m.Compoundings)
                .HasForeignKey(c => c.MedicineId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Compounding>()
                .HasOne(c => c.Chemical).WithMany(ch => ch.Compoundings)
                .HasForeignKey(c => c.ChemicalId).OnDelete(DeleteBehavior.Cascade);

            // Junction: Pharmacy <-> Medicine
            modelBuilder.Entity<PharmacyMedicine>()
                .HasOne(pm => pm.Pharmacy).WithMany(p => p.PharmacyMedicines)
                .HasForeignKey(pm => pm.PharmacyId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PharmacyMedicine>()
                .HasOne(pm => pm.Medicine).WithMany(m => m.PharmacyMedicines)
                .HasForeignKey(pm => pm.MedicineId).OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
