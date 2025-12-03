using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IIllnessService
    {
        BLIllness CreateIllness(BLIllness illness);
        BLIllness GetIllnessById(int id);
    }
}
