using Appointment.Models;
using Appointment.Models;
using Appointment.Repositories;
using Microsoft.Extensions.Logging;

namespace Appointment.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(IAppointmentRepository repository, ILogger<AppointmentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<AppointmentItem>> GetAllAppointmentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving all appointments");
            var appointments = await _repository.GetAllAsync(cancellationToken);
            _logger.LogInformation("Successfully retrieved {Count} appointments", appointments.Count());
            return appointments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving all appointments");
            throw;
        }
    }

    public async Task<AppointmentItem?> GetAppointmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Retrieving appointment with ID: {AppointmentId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid appointment ID requested: {AppointmentId}", id);
                return null;
            }

            var appointment = await _repository.GetByIdAsync(id, cancellationToken);
            if (appointment is null)
            {
                _logger.LogInformation("Appointment with ID {AppointmentId} not found", id);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved appointment with ID {AppointmentId}", id);
            }
            
            return appointment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving appointment with ID {AppointmentId}", id);
            throw;
        }
    }

    public async Task<AppointmentItem> CreateAppointmentAsync(AppointmentItem appointment, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Creating new appointment with name: {AppointmentName}", appointment?.Name);
            
            if (string.IsNullOrWhiteSpace(appointment?.Name))
            {
                _logger.LogWarning("Appointment creation failed: name is empty or null");
                throw new ArgumentException("Appointment name cannot be empty.");
            }

            var createdAppointment = await _repository.CreateAsync(appointment, cancellationToken);
            _logger.LogInformation("Appointment created successfully with ID: {AppointmentId}", createdAppointment.Id);
            return createdAppointment;
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error while creating appointment");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating appointment");
            throw;
        }
    }

    public async Task<AppointmentItem?> UpdateAppointmentAsync(int id, AppointmentItem appointment, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating appointment with ID: {AppointmentId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid appointment ID for update: {AppointmentId}", id);
                return null;
            }

            if (string.IsNullOrWhiteSpace(appointment?.Name))
            {
                _logger.LogWarning("Appointment update failed for ID {AppointmentId}: name is empty or null", id);
                throw new ArgumentException("Appointment name cannot be empty.");
            }

            var updatedAppointment = await _repository.UpdateAsync(id, appointment, cancellationToken);
            if (updatedAppointment is null)
            {
                _logger.LogInformation("Appointment with ID {AppointmentId} not found for update", id);
            }
            else
            {
                _logger.LogInformation("Appointment with ID {AppointmentId} updated successfully", id);
            }
            
            return updatedAppointment;
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error while updating appointment with ID {AppointmentId}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating appointment with ID {AppointmentId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAppointmentAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting appointment with ID: {AppointmentId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid appointment ID for delete: {AppointmentId}", id);
                return false;
            }

            var deleted = await _repository.DeleteAsync(id, cancellationToken);
            if (deleted)
            {
                _logger.LogInformation("Appointment with ID {AppointmentId} deleted successfully", id);
            }
            else
            {
                _logger.LogInformation("Appointment with ID {AppointmentId} not found for deletion", id);
            }
            
            return deleted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting appointment with ID {AppointmentId}", id);
            throw;
        }
    }
}
