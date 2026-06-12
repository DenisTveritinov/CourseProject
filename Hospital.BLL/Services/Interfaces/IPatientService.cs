using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;

namespace Hospital.BLL.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync(PatientFilterDTO filter);
        Task<PatientDTO> GetByIdAsync(int id);
        Task<PatientDTO> CreateAsync(PatientDTO patientDto);
        Task UpdateAsync(int id, PatientDTO patientDto);
        Task DeleteAsync(int id);
    }
}
