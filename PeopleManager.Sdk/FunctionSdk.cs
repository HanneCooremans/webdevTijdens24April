using System.Net.Http.Json;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Sdk
{
    public class FunctionSdk(IHttpClientFactory httpClientFactory)
    {
        public async Task<IList<FunctionResult>> Find()
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/Functions";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var functions = await response.Content.ReadFromJsonAsync<IList<FunctionResult>>();

            return functions ?? new List<FunctionResult>();
        }

        public async Task<FunctionResult?> Get(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/Functions/{id}";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var function = await response.Content.ReadFromJsonAsync<FunctionResult>();

            return function;
        }

        public async Task<ServiceResult<FunctionResult>> Create(FunctionRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/Functions";

            var response = await httpClient.PostAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var serviceResult = await response.Content.ReadFromJsonAsync<ServiceResult<FunctionResult>>();

            if (serviceResult is null)
            {
                return new ServiceResult<FunctionResult>().ApiResultEmpty();
            }

            return serviceResult;
        }

        public async Task<ServiceResult<FunctionResult>> Update(int id, FunctionRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/Functions/{id}";

            var response = await httpClient.PutAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var serviceResult = await response.Content.ReadFromJsonAsync<ServiceResult<FunctionResult>>();

            if (serviceResult is null)
            {
                return new ServiceResult<FunctionResult>().ApiResultEmpty();
            }

            return serviceResult;
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/Functions/{id}";

            var response = await httpClient.DeleteAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult>();

            if (result is null)
            {
                return new ServiceResult().ApiResultEmpty();
            }

            return result;
        }
    }
}
