namespace CleanTeeth.Domain;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid DentistId { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public void Cancel()
    {
        if (Status != AppointmentStatus.Scheduled)
        {
            throw new BusinessRuleException($"Solo se puede cancelar una cita programada");
        }

        Status = AppointmentStatus.Cancelled;
    }

}
