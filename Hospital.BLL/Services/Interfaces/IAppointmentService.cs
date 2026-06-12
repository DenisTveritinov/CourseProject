using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;

namespace Hospital.BLL.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDTO>> GetAllAppointmentsAsync(AppointmentFilterDTO filter);
        Task<AppointmentDTO> CreateAppointmentAsync(AppointmentDTO appointmentDto);
        Task CancelAppointmentAsync(int id);
    }
}
