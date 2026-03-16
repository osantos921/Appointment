using Microsoft.EntityFrameworkCore;
using Appointment.Data;
using Appointment.Models;
using Microsoft.Extensions.Logging;

namespace Appointment.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppointmentDbContext _dbContext;
    private readonly ILogger<AppointmentRepository> _logger;

    public AppointmentRepository(AppointmentDbContext dbContext, ILogger<AppointmentRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IEnumerable<AppointmentItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching all appointments from database");
            var appointments = await _dbContext.Appointments.ToListAsync(cancellationToken);
            _logger.LogDebug("Retrieved {Count} appointments from database", appointments.Count);
            return appointments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching all appointments from database");
            throw;
        }
    }

    public async Task<AppointmentItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Fetching appointment with ID {AppointmentId} from database", id);
            var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
            
            if (appointment is null)
            {
                _logger.LogDebug("Appointment with ID {AppointmentId} not found in database", id);
            }
            else
            {
                _logger.LogDebug("Appointment with ID {AppointmentId} retrieved from database", id);
            }
            
            return appointment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching appointment with ID {AppointmentId} from database", id);
            throw;
        }
    }

    public async Task<AppointmentItem> CreateAsync(AppointmentItem appointment, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Creating new appointment: {AppointmentName}", appointment.Name);
            appointment.CreatedDate = DateTime.UtcNow.ToString();
            _dbContext.Appointments.Add(appointment);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Appointment created successfully in database with ID: {AppointmentId}", appointment.Id);
            return appointment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating appointment in database");
            throw;
        }
    }

    public async Task<AppointmentItem?> UpdateAsync(int id, AppointmentItem appointment, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Updating appointment with ID: {AppointmentId}", id);
            var existingAppointment = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
            
            if (existingAppointment == null)
            {
                _logger.LogWarning("Appointment with ID {AppointmentId} not found for update", id);
                return null;
            }

            existingAppointment.Name = appointment.Name;
            existingAppointment.Description = appointment.Description;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;

            _dbContext.Appointments.Update(existingAppointment);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Appointment with ID {AppointmentId} updated successfully in database", id);
            return existingAppointment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating appointment with ID {AppointmentId} in database", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("Deleting appointment with ID: {AppointmentId}", id);
            var appointment = await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
            
            if (appointment == null)
            {
                _logger.LogWarning("Appointment with ID {AppointmentId} not found for deletion", id);
                return false;
            }

            _dbContext.Appointments.Remove(appointment);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Appointment with ID {AppointmentId} deleted successfully from database", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting appointment with ID {AppointmentId} from database", id);
            throw;
        }
    }
}
