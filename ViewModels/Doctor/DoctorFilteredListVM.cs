namespace T.ViewModels
{
    public class DoctorFilteredListVM
    {

        public DoctorFilteredVM Filter { get; set; } = null!;
        public List<DoctorVM> Doctors { get; set; } = null!;
    }
}