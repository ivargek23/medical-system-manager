using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IPrescriptionService
    {
        IEnumerable<BLPrescription> GetAll();
        BLPrescription GetById(int id);
        BLPrescription Create(BLPrescription prescription);
        BLPrescription Update(int id, BLPrescription prescription);
        BLPrescription Delete(int id);
    }
}
