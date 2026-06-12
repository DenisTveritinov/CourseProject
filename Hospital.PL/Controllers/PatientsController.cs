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
    [Authorize(Roles = "Administrator,Manager")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PatientQueryParameters query)
        {
            var patients = await _patientService.GetAllAsync(query.ToFilterDto());
            return Ok(patients.Select(p => p.ToResponse()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var patient = await _patientService.GetByIdAsync(id);
                return Ok(patient.ToResponse());
            }
            catch (HospitalException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePatientRequest request)
        {
            try
            {
                var createdPatient = await _patientService.CreateAsync(request.ToDto());
                return CreatedAtAction(nameof(GetById), new { id = createdPatient.Id }, createdPatient.ToResponse());
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientRequest request)
        {
            try
            {
                await _patientService.UpdateAsync(id, request.ToDto(id));
                return NoContent();
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _patientService.DeleteAsync(id);
                return NoContent();
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
