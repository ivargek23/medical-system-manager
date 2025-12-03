using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IPatientService
    {
        ICollection<BLPatient> GetAll();
        BLPatient? GetById(long id);
        BLPatient? Add(BLPatient patient);
        BLPatient? Update(long id, BLPatient patient);
        BLPatient? Delete(long id);
        bool CheckIfPatientExists(string oib);
        IEnumerable<BLPatient> Search(SearchPatientBL searchPatient);
        public string ExportPatientsInCsv();
    }
}
