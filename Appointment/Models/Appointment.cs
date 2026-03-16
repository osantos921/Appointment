namespace Appointment.Models;

public class AppointmentItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AppointmentDate { get; set; } = string.Empty;
    public string CreatedDate { get; set; } = string.Empty;
}
