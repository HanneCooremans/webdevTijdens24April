using PeopleManager.Dto.Results;
using PeopleManager.Model;

namespace PeopleManager.Services.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<FunctionResult> ProjectToResults(this IQueryable<Function> query)
        {
            return query.Select(function => new FunctionResult
            {
                Id = function.Id,
                Name = function.Name,
                NumberOfPeople = function.People.Count
            });
        }

        public static IQueryable<PersonResult> ProjectToResults(this IQueryable<Person> query)
        {
            return query.Select(p => new PersonResult
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Age = p.Age,
                FunctionId = p.FunctionId,
                FunctionName = p.Function != null ? p.Function.Name : null
            });
        }
    }
}
