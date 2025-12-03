using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.HelpingClasses
{
    public class DateGreaterThanNowAttribute : ValidationAttribute
    {
        public DateGreaterThanNowAttribute()
        {
            ErrorMessage = "Date must be greater than now";
        }
        public override bool IsValid(object value)
        {
            return value != null && (System.DateTime)value > System.DateTime.Now;
        }
        public override string FormatErrorMessage(string name)
        {
            return string.Format(ErrorMessageString, name);
        }
    }
}
