using BL.BLModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Validation
{
    public class BLMedicationValidator : AbstractValidator<BLMedication>
    {
        public BLMedicationValidator()
        {
            RuleFor(m => m.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Name can't be longer than 50 characters");

            RuleFor(m => m.Description)
                .NotEmpty()
                .WithMessage("Description is required")
                .MaximumLength(200).WithMessage("Description can't be longer than 200 characters");
        }
    }
}
