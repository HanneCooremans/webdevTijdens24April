using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Dto.Extensions
{
    public static class ValidationExtensions
    {
        public static ServiceResult<FunctionResult> Validate(this FunctionRequest request)
        {
            var serviceResult = new ServiceResult<FunctionResult>();

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                serviceResult.Required(nameof(request.Name));
            }

            return serviceResult;
        }
    }
}
