using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public Person GetPerson()
        {
            return new Person("zd", 18);
        }

        [HttpPost]
        public string SaveNoteRequest(SaveNoteRequest req)
        {
            System.IO.File.WriteAllText(req.Title + ".txt", req.Content);
            return "OK";
        }
    }
}
