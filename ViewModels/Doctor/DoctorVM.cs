using System.ComponentModel.DataAnnotations;
using T.Hlpers.Enums;

namespace T.ViewModels
{
    public class DoctorVM
    {
        public int Id { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = null!;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = null!;

        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}";

        [Display(Name = "Specialty")]
        public Specialties Specialty { get; set; }

        public List<AppointmentVM> Appointments { get; set; } = new List<AppointmentVM>();
    }
}