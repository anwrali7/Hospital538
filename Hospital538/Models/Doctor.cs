using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital538.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Only the image name, the image itself is in wwwroot/images/doctors
        public string MainImg { get; set; } = string.Empty;
        public bool Status { get; set; }

        // Each doctor belongs to one specialization
        public int SpecializationId { get; set; }

        [ForeignKey(nameof(SpecializationId))]
        public Specialization Specialization { get; set; } = null!;
    }
}
