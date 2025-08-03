using T.Hlpers.Enums;

namespace T.ViewModels
{
    public class PatientFilterVM
    {
        public int? Id { get; set; }
        public string? FirstName { get; set; }

        public Genders genders { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }

    }
}