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
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<IActionResult> GetAll([FromQuery] AppointmentQueryParameters query)
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync(query.ToFilterDto());
            return Ok(appointments.Select(a => a.ToResponse()));
        }

        [HttpPost]
        [Authorize(Roles = "Administrator,Manager,Registered")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
        {
            try
            {
                var createdAppointment = await _appointmentService.CreateAppointmentAsync(request.ToDto());
                return Ok(createdAppointment.ToResponse());
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrator,Manager,Registered")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _appointmentService.CancelAppointmentAsync(id);
                return NoContent();
            }
            catch (HospitalException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
