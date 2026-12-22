namespace Hospital538.Models
{
    // This class is only for the filter, it is not a table
    public class DoctorFilterVM
    {
        public string? SearchName { get; set; }
        public int? SpecializationId { get; set; }
    }
}
