using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Sdk;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class FunctionsController(FunctionSdk functionSdk) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var functions = await functionSdk.Find();
            return View(functions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm]FunctionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            await functionSdk.Create(request);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id)
        {
            var function = await functionSdk.Get(id);

            if (function is null)
            {
                return RedirectToAction("Index");
            }

            var functionRequest = new FunctionRequest
            {
                Name = function.Name
            };

            return View(functionRequest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromForm]FunctionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            await functionSdk.Update(id, request);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var function = await functionSdk.Get(id);
            return View(function);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await functionSdk.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
