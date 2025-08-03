using T.ViewModels;

namespace T.ViewModels
{
    public class PatientFilteredListVM
    {

        public PatientFilterVM Filter { get; set; } = null!;

        public List<PatientVM> patients { get; set; } = null!;
    }
}
