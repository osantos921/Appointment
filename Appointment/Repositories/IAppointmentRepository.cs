using Appointment.Models;

using Appointment.Models;

namespace Appointment.Repositories;

public interface IAppointmentRepository
{
    Task<IEnumerable<AppointmentItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AppointmentItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AppointmentItem> CreateAsync(AppointmentItem appointment, CancellationToken cancellationToken = default);
    Task<AppointmentItem?> UpdateAsync(int id, AppointmentItem appointment, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
