using Hospital.BLL.DTOs;
using Hospital.BLL.DTOs.Filters;
using Hospital.BLL.Exceptions;
using Hospital.BLL.Services;
using Hospital.DAL.Entities;
using Hospital.DAL.Repositories;
using Moq;

namespace Hospital.Tests
{
    public class DoctorServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly DoctorService _doctorService;

        public DoctorServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _doctorService = new DoctorService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_SearchBySpecialization_ReturnsMatchingDoctors()
        {
            // Arrange
            var doctors = new List<Doctor>
            {
                new Doctor { Id = 1, FirstName = "Gregory", LastName = "House", Specialization = "Diagnostics" },
                new Doctor { Id = 2, FirstName = "John", LastName = "Watson", Specialization = "Therapist" }
            };

            _unitOfWorkMock.Setup(u => u.Doctors.GetAllAsync()).ReturnsAsync(doctors);

            // Act
            var result = await _doctorService.GetAllAsync(new DoctorFilterDTO { Search = "diag" });

            // Assert
            Assert.Single(result);
            Assert.Equal("Diagnostics", result.First().Specialization);
        }

        [Fact]
        public async Task CreateAsync_EmptyLastName_ThrowsHospitalException()
        {
            // Arrange
            var doctorDto = new DoctorDTO
            {
                FirstName = "Gregory",
                LastName = "",
                Specialization = "Diagnostics"
            };

            // Act
            var exception = await Assert.ThrowsAsync<HospitalException>(() => _doctorService.CreateAsync(doctorDto));

            // Assert
            Assert.Equal("Прізвище лікаря не може бути порожнім.", exception.Message);
        }

        [Fact]
        public async Task CreateAsync_ValidData_SavesDoctor()
        {
            // Arrange
            var doctorDto = new DoctorDTO
            {
                FirstName = "Gregory",
                LastName = "House",
                Specialization = "Diagnostics"
            };

            // Act
            var result = await _doctorService.CreateAsync(doctorDto);

            // Assert
            Assert.Equal("House", result.LastName);
            _unitOfWorkMock.Verify(u => u.Doctors.AddAsync(It.IsAny<Doctor>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }
    }
}
