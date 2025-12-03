using AutoMapper;
using BL.BLModels;
using DAL.Models;
using DoctorPlatform.ViewModels;

namespace DoctorPlatform.Mapping
{
    public class MappingProfileVM : Profile
    {
        public MappingProfileVM()
        {
            CreateMap<BL.BLModels.BLMedication, MedicationVM>()
                .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions))
                .ForMember(dest => dest.TypeOfMedication, opt => opt.MapFrom(src => src.TypeOfMedication))
                .ReverseMap();

            CreateMap<PatientVM, BLPatient>()
                .ForMember(dest => dest.CheckUps, opt => opt.MapFrom(src => src.CheckUps))
                .ForMember(dest => dest.Prescriptions, opt => opt.MapFrom(src => src.Prescriptions))
                .ForMember(dest => dest.MedicalHistory, opt => opt.MapFrom(src => src.MedicalHistory))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.DateOfBirth, DateTimeKind.Utc)))
                .ReverseMap();

            CreateMap<SearchPatientVM, SearchPatientBL>().ReverseMap();

            CreateMap<PrescriptionVM, BLPrescription>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.Date, DateTimeKind.Utc)))
                .ReverseMap();
            CreateMap<MedicalHistoryVM, BLMedicalHistory>()
                .ForMember(dest => dest.Illnesses, opt => opt.MapFrom(src => src.Illnesses))
                .ReverseMap();
            CreateMap<IllnessVM, BLIllness>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.StartDate, DateTimeKind.Utc)))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.HasValue ? DateTime.SpecifyKind(src.EndDate.Value, DateTimeKind.Utc) : (DateTime?)null))
                .ReverseMap();
            CreateMap<CheckUpVM, BLCheckUp>()
                .ForMember(dest => dest.CheckUpFiles, opt => opt.MapFrom(src => src.CheckUpFiles))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.Date, DateTimeKind.Utc)))
                .ForMember(dest => dest.CheckUpType, opt => opt.MapFrom(src => src.CheckUpType))
                .ForMember(dest => dest.Doctor, opt => opt.MapFrom(src => src.Doctor))
                .ForMember(dest => dest.Patient, opt => opt.MapFrom(src => src.Patient))
                .ReverseMap();
            CreateMap<CheckUpTypeVM, BLCheckUpType>().ReverseMap();
            CreateMap<CheckUpFileVM, BLCheckUpFile>()
                .ForMember(dest => dest.CheckUp, opt => opt.MapFrom(src => src.CheckUp))
                .ReverseMap();
            CreateMap<DoctorVM, BLDoctor>()
                .ForMember(dest => dest.CheckUps, opt => opt.MapFrom(src => src.CheckUps))
                .ReverseMap();
            CreateMap<DoctorLoginVM, BLDoctorLogin>().ReverseMap();
        }
    }
}
