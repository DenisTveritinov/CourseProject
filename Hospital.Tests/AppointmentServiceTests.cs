using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.BLL.Exceptions;
using Hospital.BLL.Services;
using Hospital.DAL.Entities;
using Hospital.DAL.Repositories;
using Moq;
using System.Linq.Expressions;

namespace Hospital.Tests
{
    public class AppointmentServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly AppointmentService _appointmentService;

        public AppointmentServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _appointmentService = new AppointmentService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task CreateAppointmentAsync_TimeAlreadyTaken_ThrowsHospitalException()
        {
            // Arrange
            var appointmentDto = new AppointmentDTO
            {
                DoctorId = 1,
                PatientId = 1,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            _unitOfWorkMock.Setup(u => u.Doctors.GetByIdAsync(1))
                .ReturnsAsync(new Doctor { Id = 1 });
            _unitOfWorkMock.Setup(u => u.Patients.GetByIdAsync(1))
                .ReturnsAsync(new Patient { Id = 1 });
            _unitOfWorkMock.Setup(u => u.Appointments.FindAsync(It.IsAny<Expression<Func<Appointment, bool>>>() ))
                .ReturnsAsync(new List<Appointment> { new Appointment() });

            // Act
            var exception = await Assert.ThrowsAsync<HospitalException>(() =>
                _appointmentService.CreateAppointmentAsync(appointmentDto));

            // Assert
            Assert.Equal("Цей час у лікаря вже зайнятий.", exception.Message);
        }

        [Fact]
        public async Task CreateAppointmentAsync_DateInPast_ThrowsHospitalException()
        {
            // Arrange
            var appointmentDto = new AppointmentDTO
            {
                DoctorId = 1,
                PatientId = 1,
                AppointmentDate = DateTime.Now.AddDays(-1)
            };

            // Act
            var exception = await Assert.ThrowsAsync<HospitalException>(() =>
                _appointmentService.CreateAppointmentAsync(appointmentDto));

            // Assert
            Assert.Equal("Дата прийому повинна бути у майбутньому.", exception.Message);
        }

        [Fact]
        public async Task CreateAppointmentAsync_ValidData_SavesSuccessfully()
        {
            // Arrange
            var appointmentDto = new AppointmentDTO
            {
                DoctorId = 1,
                PatientId = 1,
                AppointmentDate = DateTime.Now.AddDays(1),
                Notes = "First visit"
            };

            _unitOfWorkMock.Setup(u => u.Doctors.GetByIdAsync(1))
                .ReturnsAsync(new Doctor { Id = 1 });
            _unitOfWorkMock.Setup(u => u.Patients.GetByIdAsync(1))
                .ReturnsAsync(new Patient { Id = 1 });
            _unitOfWorkMock.Setup(u => u.Appointments.FindAsync(It.IsAny<Expression<Func<Appointment, bool>>>() ))
                .ReturnsAsync(new List<Appointment>());

            // Act
            var result = await _appointmentService.CreateAppointmentAsync(appointmentDto);

            // Assert
            Assert.Equal(1, result.DoctorId);
            _unitOfWorkMock.Verify(u => u.Appointments.AddAsync(It.IsAny<Appointment>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAppointmentsAsync_WithDoctorFilter_ReturnsFilteredAppointments()
        {
            // Arrange
            var appointmentsFromDb = new List<Appointment>
            {
                new Appointment { Id = 1, DoctorId = 1, PatientId = 1, AppointmentDate = DateTime.Now.AddDays(1) },
                new Appointment { Id = 2, DoctorId = 2, PatientId = 1, AppointmentDate = DateTime.Now.AddDays(2) }
            };

            _unitOfWorkMock.Setup(u => u.Appointments.GetAllAsync())
                .ReturnsAsync(appointmentsFromDb);

            // Act
            var result = await _appointmentService.GetAllAppointmentsAsync(new AppointmentFilterDTO { DoctorId = 1 });

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result.First().DoctorId);
        }
    }
}
