using System.ComponentModel.DataAnnotations;

namespace Hospital.PL.Models.Requests
{
    public class CreateAppointmentRequest
    {
        [Required]
        public DateTime AppointmentDate { get; set; }

        public string? Notes { get; set; }

        [Range(1, int.MaxValue)]
        public int DoctorId { get; set; }

        [Range(1, int.MaxValue)]
        public int PatientId { get; set; }
    }
}
