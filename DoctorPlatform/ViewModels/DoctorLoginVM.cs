using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.ComponentModel.DataAnnotations;

namespace DoctorPlatform.ViewModels
{
    public class DoctorLoginVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = null!;
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(8, ErrorMessage = "Password needs to be at least 8 characters long")]

        public string Password { get; set; } = null!;
    }
}
