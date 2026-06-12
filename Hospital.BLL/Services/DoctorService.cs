using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.BLL.Exceptions;
using Hospital.BLL.Mapping;
using Hospital.BLL.Services.Interfaces;
using Hospital.DAL.Repositories;

namespace Hospital.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<DoctorDTO>> GetAllAsync(DoctorFilterDTO filter)
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync();
            var query = doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim().ToLowerInvariant();
                query = query.Where(d =>
                    d.FirstName.ToLower().Contains(search) ||
                    d.LastName.ToLower().Contains(search) ||
                    d.Specialization.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filter.Specialization))
            {
                var specialization = filter.Specialization.Trim().ToLowerInvariant();
                query = query.Where(d => d.Specialization.ToLower().Contains(specialization));
            }

            query = filter.SortBy?.ToLowerInvariant() switch
            {
                "firstname" => filter.Descending ? query.OrderByDescending(d => d.FirstName) : query.OrderBy(d => d.FirstName),
                "specialization" => filter.Descending ? query.OrderByDescending(d => d.Specialization) : query.OrderBy(d => d.Specialization),
                _ => filter.Descending ? query.OrderByDescending(d => d.LastName) : query.OrderBy(d => d.LastName)
            };

            return query.Select(d => d.ToDto()).ToList();
        }

        public async Task<DoctorDTO> GetByIdAsync(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);
            return doctor?.ToDto() ?? throw new HospitalException("Лікаря з таким ID не знайдено.");
        }

        public async Task<DoctorDTO> CreateAsync(DoctorDTO doctorDto)
        {
            ValidateDoctor(doctorDto);

            var doctor = doctorDto.ToEntity();
            await _unitOfWork.Doctors.AddAsync(doctor);
            await _unitOfWork.SaveChangesAsync();

            return doctor.ToDto();
        }

        public async Task UpdateAsync(int id, DoctorDTO doctorDto)
        {
            ValidateDoctor(doctorDto);

            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id)
                ?? throw new HospitalException("Лікаря з таким ID не знайдено.");

            doctor.FirstName = doctorDto.FirstName.Trim();
            doctor.LastName = doctorDto.LastName.Trim();
            doctor.Specialization = doctorDto.Specialization.Trim();

            _unitOfWork.Doctors.Update(doctor);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id)
                ?? throw new HospitalException("Лікаря з таким ID не знайдено.");

            var appointments = await _unitOfWork.Appointments.FindAsync(a => a.DoctorId == id);
            if (appointments.Any())
            {
                throw new HospitalException("Неможливо видалити лікаря, у якого є записи на прийом.");
            }

            _unitOfWork.Doctors.Delete(doctor);
            await _unitOfWork.SaveChangesAsync();
        }

        private static void ValidateDoctor(DoctorDTO doctorDto)
        {
            if (string.IsNullOrWhiteSpace(doctorDto.FirstName))
            {
                throw new HospitalException("Ім'я лікаря не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(doctorDto.LastName))
            {
                throw new HospitalException("Прізвище лікаря не може бути порожнім.");
            }

            if (string.IsNullOrWhiteSpace(doctorDto.Specialization))
            {
                throw new HospitalException("Спеціалізація лікаря не може бути порожньою.");
            }
        }
    }
}
