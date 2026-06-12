using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;

namespace Hospital.BLL.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDTO>> GetAllAsync(DoctorFilterDTO filter);
        Task<DoctorDTO> GetByIdAsync(int id);
        Task<DoctorDTO> CreateAsync(DoctorDTO doctorDto);
        Task UpdateAsync(int id, DoctorDTO doctorDto);
        Task DeleteAsync(int id);
    }
}
