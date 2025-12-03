using AutoMapper;
using BL.BLModels;
using BL.IServices;
using DAL.IRepositories;
using DAL.Models;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class PatientService : IPatientService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        private readonly IValidator<BLPatient> _validator;
        private const string DELIM = ",";
        public PatientService(IRepositoryFactory repoFactory, IMapper mapper, IValidator<BLPatient> validator)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
            _validator = validator;
        }
        public ICollection<BLPatient> GetAll()
        {
            var patients = _repoFactory.Patient.GetAll();
            var blPatients = _mapper.Map<ICollection<BLPatient>>(patients).ToList();
            return blPatients;
        }
        public BLPatient? GetById(long id)
        {
            var patient = _repoFactory.Patient.GetById(p => p.Id == id, "CheckUps,CheckUps.CheckUpType,CheckUps.Doctor,Prescriptions,Prescriptions.Medication,MedicalHistory.Illnesses");
            if (patient == null) throw new InvalidOperationException("Patient not found");
            var medicalHistory = patient.MedicalHistory;
            var blPatient = _mapper.Map<BLPatient>(patient);

            blPatient.CheckUps = _mapper.Map<List<BLCheckUp>>(patient.CheckUps);
            blPatient.Prescriptions = _mapper.Map<List<BLPrescription>>(patient.Prescriptions);
            blPatient.MedicalHistory = _mapper.Map<BLMedicalHistory>(medicalHistory);

            return blPatient;
        }
        public BLPatient? Add(BLPatient patient)
        {
            var validationResult = _validator.Validate(patient);
            if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);
            var existingPatient = _repoFactory.Patient.GetAll().FirstOrDefault(p => p.Oib == patient.Oib);
            if (existingPatient != null) throw new InvalidOperationException($"Patient with OIB {patient.Oib} already exists");
            var mappedPatient = _mapper.Map<Patient>(patient);
            _repoFactory.Patient.Add(mappedPatient);
            Console.WriteLine("Patient sent to repo");
            _repoFactory.Save();
            patient.Id = mappedPatient.Id;
            return patient;
        }

        public BLPatient? Delete(long id)
        {
            var patient = _repoFactory.Patient.GetById(p => p.Id == id);
            if (patient == null) throw new InvalidOperationException("Patient not found");
            _repoFactory.Patient.Delete(patient);
            _repoFactory.Save();
            return _mapper.Map<BLPatient>(patient);
        }

        public BLPatient? Update(long id, BLPatient patient)
        {
            var validationResult = _validator.Validate(patient);
            if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);
            var patientToUpdate = _repoFactory.Patient.GetById(p => p.Id == id);
            if (patientToUpdate == null) throw new InvalidOperationException("Medication not found");

            patientToUpdate.FirstName = patient.FirstName;
            patientToUpdate.LastName = patient.LastName;
            patientToUpdate.Oib = patient.Oib;
            patientToUpdate.DateOfBirth = patient.DateOfBirth;
            patientToUpdate.Sex = patient.Sex;
            patientToUpdate.MedicalHistoryId = patient.MedicalHistoryId;

            _repoFactory.Patient.Update(patientToUpdate);
            _repoFactory.Save();
            return _mapper.Map<BLPatient>(patientToUpdate);
        }

        public bool CheckIfPatientExists(string oib)
        {
            var patient = _repoFactory.Patient.GetAll().FirstOrDefault(p => p.Oib == oib);
            return patient != null;
        }

        public IEnumerable<BLPatient> Search(SearchPatientBL searchPatient)
        {
            var patients = _repoFactory.Patient.SearchPatients(searchPatient.Term);
            if (!string.IsNullOrEmpty(searchPatient.OrderBy))
            {
                switch (searchPatient.OrderBy.ToLower())
                {
                    case "last_name":
                        patients = patients.OrderBy(p => p.LastName);
                        break;
                    case "oib":
                        patients = patients.OrderBy(p => p.Oib);
                        break;
                }
            }
            patients = patients.Skip((searchPatient.Page - 1) * searchPatient.Size).Take(searchPatient.Size);
            var blPatients = _mapper.Map<IEnumerable<BLPatient>>(patients).ToList();
            return blPatients;
        }

        public string ExportPatientsInCsv()
        {
            var folder = "patients";
            if (!System.IO.Directory.Exists(folder))
            {
                System.IO.Directory.CreateDirectory(folder);
            }

            var patients = _repoFactory.Patient.GetAll();
            var blPatients = _mapper.Map<ICollection<BLPatient>>(patients).ToList();
            var csv = new StringBuilder();
            csv.AppendLine($"Id{DELIM}First Name{DELIM}Last Name{DELIM}Oib{DELIM}Date Of Birth");
            foreach (var patient in blPatients)
            {
                csv.AppendLine($"{patient.Id}{DELIM}{patient.FirstName}{DELIM}{patient.LastName}{DELIM}{patient.Oib}{DELIM}{patient.DateOfBirth}");
            }
            return csv.ToString();

        }
    }
}
