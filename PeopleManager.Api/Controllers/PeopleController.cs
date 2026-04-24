using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController(PersonService personService) : ControllerBase
    {

        //Find
        [HttpGet]
        public async Task<IActionResult> Find()
        {
            var people = await personService.Find();
            return Ok(people);
        }

        //Get
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var person = await personService.Get(id);
            return Ok(person);
        }

        //Create
        [HttpPost()]
        public async Task<IActionResult> Create(PersonRequest request)
        {
            var createdPerson = await personService.Create(request);
            if (createdPerson is null)
            {
                return Ok();
            }
            return CreatedAtAction("Get", new { id = createdPerson.Id }, createdPerson);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, PersonRequest request)
        {
            var updatedPerson = await personService.Update(id, request);
            return Ok(updatedPerson);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await personService.Delete(id);
            return Ok();
        }
    }
}
