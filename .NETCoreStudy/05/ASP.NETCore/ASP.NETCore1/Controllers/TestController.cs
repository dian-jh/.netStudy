using ASP.NETCore1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCore1.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Demo1()
        {
            Person person = new Person("zhoudian", true, DateTime.Now);
            return View(person);
        }
    }
}
