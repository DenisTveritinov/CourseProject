using Hospital.BLL.DTOs;
using Hospital.BLL.Services.Interfaces;

namespace Hospital.BLL.Services
{
    public class HospitalInfoService : IHospitalInfoService
    {
        public HospitalInfoDTO GetHospitalInfo() => new()
        {
            Name = "Міська лікарня",
            Address = "м. Київ, вул. Медична, 1",
            PhoneNumber = "+380441234567",
            WorkingHours = "Пн-Пт 08:00-18:00"
        };

        public IEnumerable<MedicalServiceDTO> GetMedicalServices() => new List<MedicalServiceDTO>
        {
            new() { Id = 1, Name = "Консультація терапевта", Description = "Первинний огляд та направлення до профільних спеціалістів." },
            new() { Id = 2, Name = "Консультація кардіолога", Description = "Огляд пацієнтів із захворюваннями серцево-судинної системи." },
            new() { Id = 3, Name = "Лабораторні аналізи", Description = "Загальні та базові лабораторні дослідження." }
        };
    }
}
