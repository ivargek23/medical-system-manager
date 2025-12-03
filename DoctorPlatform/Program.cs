using BL.BLModels;
using BL.IServices;
using BL.Mapping;
using BL.Services;
using BL.Validation;
using DAL.IRepositories;
using DAL.Models;
using DAL.Repositories;
using DoctorPlatform.Mapping;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minio;

namespace DoctorPlatform
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<IValidator<BLMedication>, BLMedicationValidator>();
            builder.Services.AddScoped<IValidator<BLPatient>, BLPatientValidator>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddControllers(
                options => options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

            builder.Services.AddAuthentication()
                .AddCookie(options => {
                    options.LoginPath = "/Doctor/Login";
                    options.LogoutPath = "/Doctor/Logout";
                    options.AccessDeniedPath = "/User/Forbidden";
                    options.SlidingExpiration = true;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
                });

            builder.Services.AddDbContext<DoctorPlatformContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("DbConnStr"));
            });

            

            builder.Services.AddScoped<IMedicationRepository, MedicationRepository>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();
            builder.Services.AddScoped<ICheckUpRepository, CheckUpRepository>();
            builder.Services.AddScoped<ICheckUpTypeRepository, CheckUpTypeRepository>();
            builder.Services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IMedicalHistoryRepository, MedicalHistoryRepository>();
            builder.Services.AddScoped<IIllnessRepository, IllnessRepository>();
            builder.Services.AddScoped<ICheckUpFileRepository, CheckUpFileRepository>();

            builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();

            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IMedicationService, MedicationService>();
            builder.Services.AddScoped<ICheckUpService, CheckUpService>();
            builder.Services.AddScoped<ICheckUpTypeService, CheckUpTypeService>();
            builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IMedicalHistoryService, MedicalHistoryService>();
            builder.Services.AddScoped<IIllnessService, IllnessService>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IMinioService, MinioService>();

            builder.Services.AddAutoMapper(typeof(MappingProfile), typeof(MappingProfileVM));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
