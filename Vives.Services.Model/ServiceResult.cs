namespace Vives.Services.Model
{
    public class ServiceResult
    {
        public IList<ServiceMessage> Messages { get; set; } = new List<ServiceMessage>();

        public bool IsSuccess => Messages.All(m =>
            m.Severity != ServiceMessageSeverity.Error
            && m.Severity != ServiceMessageSeverity.Critical);
    }

    public class ServiceResult<T>: ServiceResult
        where T: class
    {
        public T? Data { get; set; }
    }
}
