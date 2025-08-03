using T.Hlpers.Enums;

namespace T.ViewModels
{
    public class DoctorFilteredVM
    {
        public int? Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public Specialties? Specialty { get; set; }
    }
}