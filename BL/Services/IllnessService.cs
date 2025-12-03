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
    public class IllnessService : IIllnessService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public IllnessService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }
        public BLIllness CreateIllness(BLIllness illness)
        {
            var illnessEntity = _mapper.Map<DAL.Models.Illness>(illness);
            _repoFactory.Illness.Add(illnessEntity);
            _repoFactory.Save();
            illness.Id = illnessEntity.Id;
            return _mapper.Map<BLIllness>(illness);
        }

        public BLIllness GetIllnessById(int id)
        {
            var illness = _repoFactory.Illness.GetById(x => x.Id == id);
            return _mapper.Map<BLIllness>(illness);
        }
    }
}
