using System.Net.Http.Json;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;

namespace PeopleManager.Sdk
{
    public class PersonSdk(IHttpClientFactory httpClientFactory)
    {
        public async Task<IList<PersonResult>> Find()
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/People";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var people = await response.Content.ReadFromJsonAsync<IList<PersonResult>>();

            return people ?? new List<PersonResult>();
        }

        public async Task<PersonResult?> Get(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/People/{id}";

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var person = await response.Content.ReadFromJsonAsync<PersonResult>();

            return person;
        }

        public async Task<PersonResult?> Create(PersonRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/People";

            var response = await httpClient.PostAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var createdPerson = await response.Content.ReadFromJsonAsync<PersonResult>();

            return createdPerson;
        }

        public async Task<PersonResult?> Update(int id, PersonRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/People/{id}";

            var response = await httpClient.PutAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var updatedPerson = await response.Content.ReadFromJsonAsync<PersonResult>();

            return updatedPerson;
        }

        public async Task Delete(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/People/{id}";

            var response = await httpClient.DeleteAsync(route);

            response.EnsureSuccessStatusCode();
        }
    }
}
