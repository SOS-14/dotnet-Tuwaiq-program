using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using T.Hlpers.Enums;
using T.ViewModels;
namespace T.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        public Genders Gender { get; set; }
        public string Email { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }


        // Realtionships (One Patient with many Appointments)
        public List<Appointment> Appointments { get; set; } = new();

        [NotMapped]
        public int Age => Convert.ToInt16((DateTime.Today - DateOfBirth).TotalDays / 365);

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";




        public PatientVM ToPatientVM()
        {
            return new PatientVM
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                DateOfBirth = DateOfBirth,
                Age = Age,
                Appointments = Appointments.Select(a => a.ToAppoitement()).ToList(),

            };
        }
    }
}
