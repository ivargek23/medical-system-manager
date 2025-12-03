using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class MedicalHistoryService : IMedicalHistoryService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public MedicalHistoryService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }
        public BLMedicalHistory AddIllness(long illnessId, long medicalHistoryId)
        {
            var medicalHistory = _repoFactory.MedicalHistory.GetById(x => x.Id == medicalHistoryId);
            if (medicalHistory != null)
            {
                var illness = _repoFactory.Illness.GetById(x => x.Id == illnessId);
                if (illness != null)
                {
                    medicalHistory.Illnesses.Add(illness);
                    _repoFactory.MedicalHistory.Update(medicalHistory);
                    _repoFactory.Save();
                    var medicalHistoryBL = _mapper.Map<BLMedicalHistory>(medicalHistory);
                    medicalHistoryBL.Id = medicalHistory.Id;
                    return medicalHistoryBL;
                }
            }
            return null;
        }

        public BLMedicalHistory CreateUniqueMedicalHistory(BLMedicalHistory medicalHistory)
        {
            var medicalH = _repoFactory.MedicalHistory.GetById(x => x.Id == medicalHistory.Id);
            if (medicalH == null)
            {
                var medicalHistoryEntity = _mapper.Map<DAL.Models.MedicalHistory>(medicalHistory);
                _repoFactory.MedicalHistory.Add(medicalHistoryEntity);
                _repoFactory.Save();
                medicalHistory.Id = medicalHistoryEntity.Id;
                return _mapper.Map<BLMedicalHistory>(medicalHistory);
            }
            return null;
        }

        public BLMedicalHistory GetMedicalHistoryById(int id)
        {
            var medicalHistory = _repoFactory.MedicalHistory.GetById(x => x.Id == id, "Illnesses");
            return _mapper.Map<BLMedicalHistory>(medicalHistory);
        }
    }
}
