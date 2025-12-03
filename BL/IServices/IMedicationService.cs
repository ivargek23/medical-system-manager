using BL.BLModels;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IMedicationService
    {
        ICollection<BLMedication> GetAll();
        BLMedication? GetById(long id);
        BLMedication? Add(BLMedication medication);
        BLMedication? Update(long id, BLMedication medication);
        BLMedication? Delete(long id);
        IEnumerable<TypeOfMedication> GetAllMedicationTypes();
    }
}
