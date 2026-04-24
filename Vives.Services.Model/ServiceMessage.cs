namespace Vives.Services.Model
{
    public class ServiceMessage
    {
        public required string Code { get; set; }
        public ServiceMessageSeverity Severity { get; set; } = ServiceMessageSeverity.Error;
        public required string Description { get; set; }
        public string? PropertyName { get; set; }
    }
}
