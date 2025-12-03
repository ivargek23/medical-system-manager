using AutoMapper;
using BL.BLModels;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Medication, BLMedication>()
                .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions))
                .ForMember(dest => dest.TypeOfMedication, opt => opt.MapFrom(src => src.TypeOfMedication))
                .ReverseMap();

            CreateMap<Patient, BLPatient>()
                .ForMember(dest => dest.CheckUps, opt => opt.MapFrom(src => src.CheckUps))
                .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions))
                .ForMember(dest => dest.MedicalHistory, opt => opt.MapFrom(src => src.MedicalHistory))
                .ReverseMap()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.DateOfBirth, DateTimeKind.Utc))).ReverseMap();

            CreateMap<Prescription, BLPrescription>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.Date, DateTimeKind.Utc)))
                .ReverseMap();
            CreateMap<MedicalHistory, BLMedicalHistory>()
                .ForMember(dest => dest.Illnesses, opt => opt.MapFrom(src => src.Illnesses))
                .ReverseMap();
            CreateMap<Illness, BLIllness>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.StartDate, DateTimeKind.Utc)))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.HasValue ? DateTime.SpecifyKind(src.EndDate.Value, DateTimeKind.Utc) : (DateTime?)null))
                .ReverseMap();
            CreateMap<CheckUp, BLCheckUp>()
                .ForMember(dest => dest.CheckUpFiles, opt => opt.MapFrom(src => src.CheckUpFiles))
                .ForMember(dest => dest.CheckUpType, opt => opt.MapFrom(src => src.CheckUpType))
                .ForMember(dest => dest.Doctor, opt => opt.MapFrom(src => src.Doctor))
                .ForMember(dest => dest.Patient, opt => opt.MapFrom(src => src.Patient))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.Date, DateTimeKind.Utc)))
                .ReverseMap();

            CreateMap<CheckUpType, BLCheckUpType>().ReverseMap();
            CreateMap<CheckUpFile, BLCheckUpFile>()
                .ForMember(dest => dest.CheckUp, opt => opt.MapFrom(src => src.CheckUp))
                .ReverseMap();
            CreateMap<Doctor, BLDoctor>()
                .ForMember(dest => dest.CheckUps, opt => opt.MapFrom(src => src.CheckUps))
                .ReverseMap();
        }
    }
}
