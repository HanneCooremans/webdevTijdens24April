using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FunctionsController(FunctionService functionService) : ControllerBase
    {

        //Find
        [HttpGet]
        public async Task<IActionResult> Find()
        {
            var functions = await functionService.Find();
            return Ok(functions);
        }

        //Get
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var function = await functionService.Get(id);
            return Ok(function);
        }

        //Create
        [HttpPost()]
        public async Task<IActionResult> Create(FunctionRequest request)
        {
            var serviceResult = await functionService.Create(request);
            if (!serviceResult.IsSuccess || serviceResult.Data is null)
            {
                return Ok(serviceResult);
            }
            return CreatedAtAction("Get", new { id = serviceResult.Data.Id }, serviceResult);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, FunctionRequest request)
        {
            var updatedFunction = await functionService.Update(id, request);
            return Ok(updatedFunction);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await functionService.Delete(id);
            return Ok();
        }
    }
}
