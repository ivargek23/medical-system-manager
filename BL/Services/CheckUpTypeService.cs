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
    public class CheckUpTypeService : ICheckUpTypeService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public CheckUpTypeService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }
        public ICollection<BLCheckUpType> GetAll()
        {
            var checkUpTypes = _repoFactory.CheckUpType.GetAll();
            var blCheckUpTypes = _mapper.Map<ICollection<BLCheckUpType>>(checkUpTypes).ToList();

            return blCheckUpTypes;
        }

        public BLCheckUpType GetById(long id)
        {
            var checkUpType = _repoFactory.CheckUpType.GetById(c => c.Id == id);
            if (checkUpType == null) throw new InvalidOperationException("CheckUpType not found");
            return _mapper.Map<BLCheckUpType>(checkUpType);
        }
    }
}
