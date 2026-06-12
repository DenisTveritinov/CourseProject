using Hospital.BLL.Exceptions;
using Hospital.BLL.Services.Interfaces;
using Hospital.PL.Mapping;
using Hospital.PL.Models.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.PL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private const string RegisteredRoles = "Administrator,Manager,Registered";
        private const string ManagerRoles = "Administrator,Manager";
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [Authorize(Roles = RegisteredRoles)]
        public async Task<IActionResult> GetAll([FromQuery] DoctorQueryParameters query)
        {
            var doctors = await _doctorService.GetAllAsync(query.ToFilterDto());
            return Ok(doctors.Select(d => d.ToResponse()));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = RegisteredRoles)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var doctor = await _doctorService.GetByIdAsync(id);
                return Ok(doctor.ToResponse());
            }
            catch (HospitalException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = ManagerRoles)]
        public async Task<IActionResult> Create([FromBody] CreateDoctorRequest request)
        {
            try
            {
                var createdDoctor = await _doctorService.CreateAsync(request.ToDto());
                return CreatedAtAction(nameof(GetById), new { id = createdDoctor.Id }, createdDoctor.ToResponse());
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = ManagerRoles)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorRequest request)
        {
            try
            {
                await _doctorService.UpdateAsync(id, request.ToDto(id));
                return NoContent();
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = ManagerRoles)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _doctorService.DeleteAsync(id);
                return NoContent();
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
