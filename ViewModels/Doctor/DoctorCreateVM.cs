using System.ComponentModel.DataAnnotations;
using T.Hlpers.Enums;

namespace T.ViewModels
{
    public class DoctorCreateVM
    {
        [Required(ErrorMessage = "First Name is required")]
        [Display(Name = "First Name")]
        [MaxLength(50, ErrorMessage = "First Name cannot exceed 50 characters")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name is required")]
        [Display(Name = "Last Name")]
        [MaxLength(50, ErrorMessage = "Last Name cannot exceed 50 characters")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Specialty is required")]
        [Display(Name = "Specialty")]
        public Specialties Specialty { get; set; }
    }
}