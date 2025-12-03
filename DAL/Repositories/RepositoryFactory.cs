using DAL.IRepositories;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly DoctorPlatformContext _context;
        public RepositoryFactory(DoctorPlatformContext context)
        {
            _context = context;
            Medication = new MedicationRepository(_context);
            Patient = new PatientRepository(_context);
            CheckUp = new CheckUpRepository(_context);
            CheckUpType = new CheckUpTypeRepository(_context);
            Prescription = new PrescriptionRepository(_context);
            Doctor = new DoctorRepository(_context);
            MedicalHistory = new MedicalHistoryRepository(_context);
            Illness = new IllnessRepository(_context);
            CheckUpFile = new CheckUpFileRepository(_context);
        }

        public IMedicationRepository Medication { get; set; }
        public IPatientRepository Patient { get; set; }
        public ICheckUpRepository CheckUp { get; set; }
        public ICheckUpTypeRepository CheckUpType { get; set; }
        public ICheckUpFileRepository CheckUpFile { get; set; }
        public IPrescriptionRepository Prescription { get; set; }
        public IDoctorRepository Doctor { get; set; }
        public IMedicalHistoryRepository MedicalHistory { get; set; }
        public IIllnessRepository Illness { get; set; }
        public void Save()
        {
            try
            {
                _context.SaveChanges();
                Console.WriteLine("SaveChanges executed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveChanges failed: {ex.Message}");
                throw;
            }
        }
    }
}
