using Microsoft.EntityFrameworkCore;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using PeopleManager.Model;
using PeopleManager.Repository;
using PeopleManager.Services.Extensions;

namespace PeopleManager.Services
{
    public class PersonService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public async Task<IList<PersonResult>> Find()
        {
            var people = await dbContext.People
                .AsNoTracking()
                .ProjectToResults()
                .ToListAsync();

            return people;
        }

        //Get (één)
        public async Task<PersonResult?> Get(int id)
        {
            var person = await dbContext.People
                .AsNoTracking()
                .ProjectToResults()
                .FirstOrDefaultAsync(p => p.Id == id);

            return person;
        }


        //Create
        public async Task<PersonResult?> Create(PersonRequest request)
        {
            var person = new Person
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Age = request.Age,
                FunctionId = request.FunctionId,
                CreatedDate = DateTime.UtcNow
            };

            dbContext.People.Add(person);
            await dbContext.SaveChangesAsync();
            return await Get(person.Id);
        }

        //Update
        public async Task<PersonResult?> Update(int id, PersonRequest request)
        {
            var existingPerson = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);
            if (existingPerson == null)
            {
                return null;
            }

            existingPerson.FirstName = request.FirstName;
            existingPerson.LastName = request.LastName;
            existingPerson.Email = request.Email;
            existingPerson.FunctionId = request.FunctionId;

            existingPerson.UpdatedDate = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            return await Get(existingPerson.Id);
        }

        //Delete
        public async Task Delete(int id)
        {
            var person = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
            {
                return;
            }

            dbContext.People.Remove(person);
            await dbContext.SaveChangesAsync();

        }
    }
}
