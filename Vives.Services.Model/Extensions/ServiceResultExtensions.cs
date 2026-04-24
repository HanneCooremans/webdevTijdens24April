namespace Vives.Services.Model.Extensions
{
    public static class ServiceResultExtensions
    {
        public static T ApiResultEmpty<T>(this T serviceResult)
            where T: ServiceResult
        {
            serviceResult.Messages.Add(new ServiceMessage
            {
                Code = "ApiResultEmpty",
                Description = "Api Result was empty",
                Severity = ServiceMessageSeverity.Critical
            });

            return serviceResult;
        }

        public static ServiceResult NotFound(this ServiceResult serviceResult, string entity)
        {
            serviceResult.Messages.Add(new ServiceMessage
            {
                Code = "NotFound",
                Description = $"Could not find {entity}"
            });

            return serviceResult;
        }

        public static ServiceResult<T> Required<T>(this ServiceResult<T> serviceResult, string propertyName)
            where T: class
        {
            serviceResult.Messages.Add(new ServiceMessage
            {
                Code = "Required",
                Description = $"{propertyName} is required",
                Severity = ServiceMessageSeverity.Error,
                PropertyName = propertyName
            });

            return serviceResult;
        }
    }
}
