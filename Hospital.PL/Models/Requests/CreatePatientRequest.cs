using System.ComponentModel.DataAnnotations;

namespace Hospital.PL.Models.Requests
{
    public class CreatePatientRequest
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
