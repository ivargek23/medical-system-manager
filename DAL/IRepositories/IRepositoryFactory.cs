using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IRepositories
{
    public interface IRepositoryFactory
    {
        IMedicationRepository Medication { get; set; }
        IPatientRepository Patient { get; set; }
        ICheckUpRepository CheckUp { get; set; }
        ICheckUpTypeRepository CheckUpType { get; set; }
        ICheckUpFileRepository CheckUpFile { get; set; }
        IPrescriptionRepository Prescription { get; set; }
        IDoctorRepository Doctor { get; set; }
        IMedicalHistoryRepository MedicalHistory { get; set; }
        IIllnessRepository Illness { get; set; }

        void Save();
    }
}
