using BL.BLModels;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface ICheckUpTypeService
    {
        ICollection<BLCheckUpType> GetAll();
        BLCheckUpType GetById(long id);
    }
}
