using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Sdk;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(
        PersonSdk personService,
        FunctionSdk functionSdk) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var people = await personService.Find();
            return View(people);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return await CreateEditView("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm]PersonRequest request)
        {
            if (!ModelState.IsValid)
            {
                return await CreateEditView("Create", request);
            }

            await personService.Create(request);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var person = await personService.Get(id);

            if (person is null)
            {
                return RedirectToAction("Index");
            }

            var personRequest = new PersonRequest
            {
                FirstName = person.FirstName,
                LastName = person.LastName,
                Email = person.Email,
                Age = person.Age,
                FunctionId = person.FunctionId
            };

            return await CreateEditView("Edit", personRequest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, [FromForm]PersonRequest request)
        {
            if (!ModelState.IsValid)
            {
                return await CreateEditView("Edit", request);
            }

            await personService.Update(id, request);

            return RedirectToAction("Index");
        }

        [AspMvcView]
        private async Task<IActionResult> CreateEditView([AspMvcView]string viewName, PersonRequest? request = null)
        {
            

            var functions = await functionSdk.Find();
            ViewBag.Functions = functions;
            return View(viewName, request);
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var person = await personService.Get(id);
            return View(person);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await personService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
