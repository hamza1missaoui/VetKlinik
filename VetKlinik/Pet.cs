using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models
{
    public class Pet
    {
        public int Id { get; set; }
        [Required, StringLength(60)] public string Name { get; set; } = "";
        [Required, StringLength(60)] public string Species { get; set; } = "";
        [StringLength(60)] public string? Breed { get; set; }
        [DataType(DataType.Date)] public DateTime BirthDate { get; set; }
        [Range(0.01, 500)] public double WeightKg { get; set; }
        public string? PhotoPath { get; set; }
        public string OwnerId { get; set; } = "";
        public AppUser? Owner { get; set; }
        public List<VaccineRecord> Vaccines { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}