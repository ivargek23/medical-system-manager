using AutoMapper;
using BL.BLModels;
using BL.IServices;
using BL.Security;
using DAL.IRepositories;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public DoctorService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }
        public BLDoctor CheckIfDoctorExists(string username)
        {
            var dbDoctor = _repoFactory.Doctor.GetAll().FirstOrDefault(d => d.Username == username);
            if (dbDoctor == null)
            {
                return null;
            }
            return _mapper.Map<BLDoctor>(dbDoctor);
        }

        public BLDoctor CheckLoginCredentials(BLDoctorLogin bLDoctorLogin)
        {
            var dbDoctor = _repoFactory.Doctor.GetAll().FirstOrDefault(d => d.Username == bLDoctorLogin.Username) ?? throw new InvalidOperationException("Doctor not found");
            var b64hash = PasswordHashProvider.GetHash(bLDoctorLogin.Password, dbDoctor.PwdSalt);
            if (b64hash != dbDoctor.PwdHash) return null;
            return _mapper.Map<BLDoctor>(dbDoctor);
        }

        public void DeleteDoctor(int id)
        {
            var dbDoctor = _repoFactory.Doctor.GetById(d => d.Id == id) ?? throw new InvalidOperationException("Doctor not found");
            _repoFactory.Doctor.Delete(dbDoctor);
            _repoFactory.Save();
        }

        public BLDoctor GetDoctorById(int id)
        {
            var dbDoctor = _repoFactory.Doctor.GetById(d => d.Id == id);
            return dbDoctor == null ? throw new InvalidOperationException("Doctor not found") : _mapper.Map<BLDoctor>(dbDoctor);
        }

        public BLDoctor GetDoctorByUsername(string username)
        {
            var dbDoctor = _repoFactory.Doctor.GetAll().FirstOrDefault(d => d.Username == username);
            return dbDoctor == null ? throw new InvalidOperationException("Doctor not found") : _mapper.Map<BLDoctor>(dbDoctor);
        }

        public string Login(BLDoctorLogin bLDoctorLogin)
        {
            return "Logince";
        }

        public BLDoctor Register(BLDoctor doctor)
        {
            var trimmedUsername = doctor.Username.Trim();
            if (_repoFactory.Doctor.GetAll().Any(d => d.Username == trimmedUsername))
            {
                throw new InvalidOperationException("Username already exists");
            }

            var b64salt = PasswordHashProvider.GetSalt();
            var b64hash = PasswordHashProvider.GetHash(doctor.Password, b64salt);

            var doctorToAdd = _mapper.Map<Doctor>(doctor);
            doctorToAdd.PwdSalt = b64salt;
            doctorToAdd.PwdHash = b64hash;
            _repoFactory.Doctor.Add(doctorToAdd);
            _repoFactory.Save();

            doctor.Id = doctorToAdd.Id;

            return doctor;
        }

        public BLDoctor UpdateDoctor(BLDoctor doctor)
        {
            var dbDoctor = _repoFactory.Doctor.GetById(d => d.Id == doctor.Id) ?? throw new InvalidOperationException("Doctor not found");
            dbDoctor.FirstName = doctor.FirstName;
            dbDoctor.LastName = doctor.LastName;
            dbDoctor.Oib = doctor.Oib;
            dbDoctor.Title = doctor.Title;
            dbDoctor.Specialization = doctor.Specialization;
            dbDoctor.Email = doctor.Email;

            _repoFactory.Doctor.Update(dbDoctor);
            _repoFactory.Save();

            return doctor;
        }
    }
}
