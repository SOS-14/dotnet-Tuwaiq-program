using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using T.Hlpers.Enums;
using T.ViewModels;
namespace T.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string FullName => $"{FirstName} {LastName}";

        [MaxLength(50)]
        public Specialties Specialty { get; set; }

        // Realtionships (One Doctor with many Appointments)
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();


        public DoctorVM ToDoctorVM()
        {
            return new DoctorVM
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Specialty = Specialty,
                Appointments = Appointments.Select(a => a.ToAppoitement()).ToList(),
            };
        }

    }
}