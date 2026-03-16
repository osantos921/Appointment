using Appointment.Models;

using Appointment.Models;

namespace Appointment.Services;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentItem>> GetAllAppointmentsAsync(CancellationToken cancellationToken = default);
    Task<AppointmentItem?> GetAppointmentByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AppointmentItem> CreateAppointmentAsync(AppointmentItem appointment, CancellationToken cancellationToken = default);
    Task<AppointmentItem?> UpdateAppointmentAsync(int id, AppointmentItem appointment, CancellationToken cancellationToken = default);
    Task<bool> DeleteAppointmentAsync(int id, CancellationToken cancellationToken = default);
}
