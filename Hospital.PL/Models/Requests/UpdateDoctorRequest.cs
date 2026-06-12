using System.ComponentModel.DataAnnotations;

namespace Hospital.PL.Models.Requests
{
    public class UpdateDoctorRequest
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;
    }
}
