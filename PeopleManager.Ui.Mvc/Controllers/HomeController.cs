using Microsoft.AspNetCore.Mvc;
using PeopleManager.Sdk;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class HomeController(PersonSdk personSdk) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var people = await personSdk.Find();
            return View(people);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
