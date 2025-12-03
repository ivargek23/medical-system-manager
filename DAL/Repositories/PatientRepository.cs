using DAL.IRepositories;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        public PatientRepository(DoctorPlatformContext context) : base(context)
        {
        }

        public IEnumerable<Patient> SearchPatients(string searchTerm)
        {
            var patients = dbSet.Where(p => p.LastName.Contains(searchTerm) || p.Oib.Contains(searchTerm));

            return patients;
        }
    }
}
