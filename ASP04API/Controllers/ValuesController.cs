using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP04API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpGet]
        // https://localhost:7206/api/values
        public ValueDTO Get()
        {
            return new ValueDTO { Value = 1 };
        }

        [HttpGet("random/{range}")]
        // https://localhost:7206/api/values/random
        public ActionResult<ValueDTO> GetRandom(int range = 10)
        {
            if (range <= 0) return BadRequest("You are so dumb! Range must be greater than 0");
            var rnd = Random.Shared.Next(range);
            return new ValueDTO { Value = rnd };
        }

        [HttpPost]
        public ActionResult<ValueDTO> Post(ValueDTO value)
        {
            if (value == null) return BadRequest("Value cannot be null");
            return Ok(value);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            // For demonstration purposes, we'll just return NoContent.
            return NoContent();
        }
    }

    public class ValueDTO
    {
        public int Value { get; set; }
    }
}
