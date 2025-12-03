using BL.BLModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.IServices
{
    public interface IDoctorService
    {
        public BLDoctor Register(BLDoctor doctor);
        public string Login(BLDoctorLogin bLDoctorLogin);
        public BLDoctor GetDoctorById(int id);
        public BLDoctor GetDoctorByUsername(string username);
        public BLDoctor CheckIfDoctorExists(string username);
        public BLDoctor CheckLoginCredentials(BLDoctorLogin bLDoctorLogin);
        public BLDoctor UpdateDoctor(BLDoctor doctor);
        public void DeleteDoctor(int id);
    }
}
