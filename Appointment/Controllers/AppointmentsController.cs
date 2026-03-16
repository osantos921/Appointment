using Microsoft.AspNetCore.Mvc;
using Appointment.Models;
using Appointment.Services;

namespace Appointment.Controllers;

[ApiController]
[Route("[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;
    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(IAppointmentService service, ILogger<AppointmentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all appointments
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all appointments</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<AppointmentItem>>> GetAppointments(CancellationToken cancellationToken)
    {
        try
        {
            var appointments = await _service.GetAllAppointmentsAsync(cancellationToken);
            return Ok(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving appointments");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving appointments");
        }
    }

    /// <summary>
    /// Get appointment by ID
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Appointment details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AppointmentItem>> GetAppointmentById(int id, CancellationToken cancellationToken)
    {
        try
        {
            if (id <= 0)
                return BadRequest("Invalid appointment ID");

            var appointment = await _service.GetAppointmentByIdAsync(id, cancellationToken);
            if (appointment is null)
                return NotFound($"Appointment with ID {id} not found");

            return Ok(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving appointment with ID {AppointmentId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the appointment");
        }
    }

    /// <summary>
    /// Create a new appointment
    /// </summary>
    /// <param name="appointment">Appointment data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created appointment</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AppointmentItem>> CreateAppointment(
        [FromBody] AppointmentItem appointment,
        CancellationToken cancellationToken)
    {
        try
        {
            if (appointment is null)
                return BadRequest("Appointment data is required");

            if (string.IsNullOrWhiteSpace(appointment.Name))
                return BadRequest("Appointment name is required");

            var createdAppointment = await _service.CreateAppointmentAsync(appointment, cancellationToken);
            return CreatedAtAction(nameof(GetAppointmentById), new { id = createdAppointment.Id }, createdAppointment);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error while creating appointment");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating appointment");
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the appointment");
        }
    }

    /// <summary>
    /// Update an existing appointment
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <param name="appointment">Updated appointment data</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated appointment</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AppointmentItem>> UpdateAppointment(
        int id,
        [FromBody] AppointmentItem appointment,
        CancellationToken cancellationToken)
    {
        try
        {
            if (id <= 0)
                return BadRequest("Invalid appointment ID");

            if (appointment is null)
                return BadRequest("Appointment data is required");

            if (string.IsNullOrWhiteSpace(appointment.Name))
                return BadRequest("Appointment name is required");

            var updatedAppointment = await _service.UpdateAppointmentAsync(id, appointment, cancellationToken);
            if (updatedAppointment is null)
                return NotFound($"Appointment with ID {id} not found");

            return Ok(updatedAppointment);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error while updating appointment with ID {AppointmentId}", id);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating appointment with ID {AppointmentId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the appointment");
        }
    }

    /// <summary>
    /// Delete an appointment
    /// </summary>
    /// <param name="id">Appointment ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content response</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
    {
        try
        {
            if (id <= 0)
                return BadRequest("Invalid appointment ID");

            var result = await _service.DeleteAppointmentAsync(id, cancellationToken);
            if (!result)
                return NotFound($"Appointment with ID {id} not found");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting appointment with ID {AppointmentId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the appointment");
        }
    }
}
