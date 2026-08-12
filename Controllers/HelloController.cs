
using Microsoft.AspNetCore.Mvc;
namespace FirstApi.Controllers
{


    [ApiController]
    [Route("api/[Controller]")]
    public class HelloController : ControllerBase
    {
        private static List<string> names = new List<string> { "Ahmad", "Sara" };

        [HttpGet]
        public List<string>GetAll()
        {

            return names;
        }
        [HttpPost]
        public string Add([FromBody] string name)
        {
            names.Add(name);
            return "Added:" + name;
        }
        [HttpDelete("{name}")]
        public string Delete(string name)
        {
            names.Remove(name);
            return "Delete: " + name;
        }
    }
}