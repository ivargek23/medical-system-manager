using BL.BLModels;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Validation
{
    public class BLPatientValidator : AbstractValidator<BLPatient>
    {
        public BLPatientValidator()
        {
            RuleFor(p => p.FirstName)
                .NotEmpty()
                .WithMessage("First name is required")
                .MaximumLength(50).WithMessage("First name can't be longer than 50 characters");

            RuleFor(p => p.LastName)
                .NotEmpty()
                .WithMessage("Last name is required")
                .MaximumLength(50).WithMessage("Last name can't be longer than 50 characters");
        }
    }
}
