using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface ICheckUpService
    {
        ICollection<BLCheckUp> GetAllCheckUpsForPatient(long patientId);
        BLCheckUp? GetCheckUpById(long id);
        ICollection<BLCheckUp> GetAllCheckUps();
        BLCheckUp? AddCheckUp(BLCheckUp checkUp);
        BLCheckUp? UpdateCheckUp(long id, BLCheckUp checkUp);
        BLCheckUp? DeleteCheckUp(long id);
    }
}
