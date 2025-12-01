/*
 using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]  // Required for Swagger and API behavior
    [Route("api/[controller]")]  // Base route: /api/home
    public class HomeController : ControllerBase  // Use ControllerBase for APIs
    {
        static List<string> strings = new List<string>()
        {
            "value0", "value1", "value2"
        };

        [HttpGet]  // GET /api/home
        public IEnumerable<string> Get()
        {
            return strings;
        }

        [HttpGet("{id}")]  // GET /api/home/0, /api/home/1, etc.
        public ActionResult<string> Get(int id)
        {
            if (id < 0 || id >= strings.Count) return NotFound();
            return strings[id];
        }

        [HttpPost]  // POST /api/home
        public ActionResult Post([FromBody] string value)
        {
            strings.Add(value);
            return Ok(value);
        }

        [HttpPut("{id}")]  // PUT /api/home/0
        public ActionResult Put(int id, [FromBody] string value)
        {
            if (id < 0 || id >= strings.Count) return NotFound();
            strings[id] = value;
            return NoContent();
        }

        [HttpDelete("{id}")]  // DELETE /api/home/0
        public ActionResult Delete(int id)
        {
            if (id < 0 || id >= strings.Count) return NotFound();
            strings.RemoveAt(id);
            return NoContent();
        }
    }
}

*/