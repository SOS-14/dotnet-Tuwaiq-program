using System.ComponentModel.DataAnnotations;
using System.Data;
using T.Hlpers.Enums;
using T.ViewModels;
namespace T.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        public int? PatientId { get; set; }

        public int? DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public Statuses Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public Patient Patient { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;

        public AppointmentVM ToAppoitement()
        {
            return new AppointmentVM
            {
                Id = Id,
                AppointmentDate = AppointmentDate,
                DoctorId = (int)DoctorId,
                PatientId = (int)PatientId,
                RawStatus = Status.ToString(),
                DoctorName = Doctor.FullName,
                PatientName = Patient.FullName

            };
        }
    }
}