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
    public class MedicationService : IMedicationService
    {
        private readonly IRepositoryFactory _repoFactory;
        private readonly IMapper _mapper;
        private readonly IValidator<BLMedication> _validator;

        public MedicationService(IRepositoryFactory repoFactory, IMapper mapper, IValidator<BLMedication> validator)
        {
            _repoFactory = repoFactory;
            _mapper = mapper;
            _validator = validator;
        }
        public ICollection<BLMedication> GetAll()
        {
            var medications = _repoFactory.Medication.GetAll();
            var blMedications = _mapper.Map<ICollection<BLMedication>>(medications).ToList();
            return blMedications;
        }
        public BLMedication? GetById(long id)
        {
            var medication = _repoFactory.Medication.GetById(m => m.Id == id);
            if (medication == null) throw new InvalidOperationException("Medication not found");
            return _mapper.Map<BLMedication>(medication);
        }

        public BLMedication? Add(BLMedication medication)
        {
            var validationResult = _validator.Validate(medication);
            if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);
            var existingMedication = _repoFactory.Medication.GetAll().FirstOrDefault(m => m.Name == medication.Name);
            if (existingMedication != null) throw new InvalidOperationException($"Medication with name {medication.Name} already exists");

            var mappedMedication = _mapper.Map<Medication>(medication);
            _repoFactory.Medication.Add(mappedMedication);
            _repoFactory.Save();
            return _mapper.Map<BLMedication>(mappedMedication);
        }
        public BLMedication? Update(long id, BLMedication medication)
        {
            var validationResult = _validator.Validate(medication);
            if (!validationResult.IsValid) throw new ValidationException(validationResult.Errors);
            var medicationToUpdate = _repoFactory.Medication.GetById(m => m.Id == id);
            if (medicationToUpdate == null) throw new InvalidOperationException("Medication not found");

            medicationToUpdate.Name = medication.Name;
            medicationToUpdate.Description = medication.Description;
            medicationToUpdate.Dosage = medication.Dosage;
            medicationToUpdate.TypeOfMedication = medication.TypeOfMedication;

            _repoFactory.Medication.Update(medicationToUpdate);
            _repoFactory.Save();
            return _mapper.Map<BLMedication>(medicationToUpdate);
        }

        public BLMedication? Delete(long id)
        {
            var medication = _repoFactory.Medication.GetById(m => m.Id == id);
            if (medication == null) throw new InvalidOperationException("Medication not found");
            _repoFactory.Medication.Delete(medication);
            _repoFactory.Save();
            return _mapper.Map<BLMedication>(medication);
        }

        public IEnumerable<TypeOfMedication> GetAllMedicationTypes()
        {
            var typesOfMedication = Enum.GetValues(typeof(TypeOfMedication)).Cast<TypeOfMedication>();

            return typesOfMedication;
        }
    }
}
