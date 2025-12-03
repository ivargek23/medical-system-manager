using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.IRepositories;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class CheckUpService : ICheckUpService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public CheckUpService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }

        public ICollection<BLCheckUp> GetAllCheckUpsForPatient(long patientId)
        {
            var checkUps = _repoFactory.CheckUp.GetAll().Where(c => c.PatientId == patientId);
            var blCheckUps = _mapper.Map<ICollection<BLCheckUp>>(checkUps).ToList();

            return blCheckUps;
        }

        public BLCheckUp? GetCheckUpById(long id)
        {
            var checkUp = _repoFactory.CheckUp.GetById(p => p.Id == id, "CheckUpFiles,Doctor,Patient,CheckUpType");
            if (checkUp == null) throw new InvalidOperationException("CheckUp not found");
            var blCheckUp = _mapper.Map<BLCheckUp>(checkUp);

            return blCheckUp;
        }
        public BLCheckUp? AddCheckUp(BLCheckUp checkUp)
        {
            var mappedCheckUp = _mapper.Map<CheckUp>(checkUp);
            _repoFactory.CheckUp.Add(mappedCheckUp);
            _repoFactory.Save();
            checkUp.Id = mappedCheckUp.Id;
            return checkUp;
        }

        public BLCheckUp? DeleteCheckUp(long id)
        {
            var checkUp = _repoFactory.CheckUp.GetById(p => p.Id == id);
            if (checkUp == null) throw new InvalidOperationException("CheckUp not found");

            _repoFactory.CheckUp.Delete(checkUp);
            _repoFactory.Save();

            return _mapper.Map<BLCheckUp>(checkUp);
        }

        public BLCheckUp? UpdateCheckUp(long id, BLCheckUp checkUp)
        {
            var existingCheckUp = _repoFactory.CheckUp.GetById(p => p.Id == id);
            if (existingCheckUp == null) throw new InvalidOperationException("CheckUp not found");

            existingCheckUp.PatientId = checkUp.PatientId;
            existingCheckUp.CheckUpTypeId = checkUp.CheckUpTypeId;
            existingCheckUp.Date = checkUp.Date;
            if (checkUp.CheckUpFiles == null)
            {
                existingCheckUp.CheckUpFiles = null;
            }
            else
            {
                existingCheckUp.CheckUpFiles = _mapper.Map<List<CheckUpFile>>(checkUp.CheckUpFiles);
            }

            _repoFactory.CheckUp.Update(existingCheckUp);
            _repoFactory.Save();

            return _mapper.Map<BLCheckUp>(existingCheckUp);
        }

        public ICollection<BLCheckUp> GetAllCheckUps()
        {
            var checkUps = _repoFactory.CheckUp.GetAll("Patient,Doctor,CheckUpType");
            var blCheckUps = _mapper.Map<ICollection<BLCheckUp>>(checkUps).ToList();
            return blCheckUps;
        }
    }
}
