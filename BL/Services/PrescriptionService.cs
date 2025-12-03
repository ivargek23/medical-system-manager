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
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        public PrescriptionService(IRepositoryFactory repoFactory, IMapper mapper)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
        }
        public BLPrescription Create(BLPrescription prescription)
        {
            var dbPrescription = _mapper.Map<Prescription>(prescription);
            _repoFactory.Prescription.Add(dbPrescription);
            _repoFactory.Save();

            return _mapper.Map<BLPrescription>(dbPrescription);
        }

        public BLPrescription Delete(int id)
        {
            var prescription = _repoFactory.Prescription.GetById(p => p.Id == id);
            _repoFactory.Prescription.Delete(prescription);
            _repoFactory.Save();
            return _mapper.Map<BLPrescription>(prescription);
        }

        public IEnumerable<BLPrescription> GetAll()
        {
            var prescriptions = _repoFactory.Prescription.GetAll();
            var patientOnPrescriptionObject = prescriptions.Select(p => p.Patient).ToList();
            var medicationOnPrescriptionObject = prescriptions.Select(p => p.Medication).ToList();
            var mappedPrescriptions = _mapper.Map<IEnumerable<BLPrescription>>(prescriptions);
            return mappedPrescriptions;
        }

        public BLPrescription GetById(int id)
        {
            var prescription = _repoFactory.Prescription.GetById(p => p.Id == id);
            return _mapper.Map<BLPrescription>(prescription);
        }

        public BLPrescription Update(int id, BLPrescription prescription)
        {
            var dbPrescription = _repoFactory.Prescription.GetById(p => p.Id == id);
            dbPrescription.PatientId = prescription.PatientId;
            dbPrescription.MedicationId = prescription.MedicationId;
            dbPrescription.Frequency = prescription.Frequency;
            dbPrescription.Duration = prescription.Duration;
            dbPrescription.Date = prescription.Date;

            _repoFactory.Prescription.Update(dbPrescription);
            _repoFactory.Save();
            return _mapper.Map<BLPrescription>(dbPrescription);
        }
    }
}
