using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IMedicalHistoryService
    {
        BLMedicalHistory CreateUniqueMedicalHistory(BLMedicalHistory medicalHistory);
        BLMedicalHistory GetMedicalHistoryById(int id);
        BLMedicalHistory AddIllness(long illnessId, long medicalHistoryId);
    }
}
