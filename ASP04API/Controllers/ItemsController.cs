using ASP04API.Data;
using ASP04API.DTOs;
using ASP04API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP04API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly ILogger<ItemsController> _logger;
        private readonly ItemsDbContext _db;

        public ItemsController(ILogger<ItemsController> logger, ItemsDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ItemDTO>>> GetItemsAsync(CancellationToken ct)
        {
            _logger.LogInformation("Fetching all items from the database.");
            var items = _db.Items.Select(item => new ItemDTO
            {
                Id = item.Id,
                Value = item.Value
            }).ToList<ItemDTO>();
            return Ok(items);
        }

        [HttpGet("{id}")]
        [Produces("application/json")]
        public ActionResult<ItemDTO> GetItem(int id)
        {
            var item = _db.Items.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            var itemDTO = new ItemDTO
            {
                Id = item.Id,
                Value = item.Value
            };
            return Ok(itemDTO);
        }

        [HttpPost]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ItemDTO> CreateItem(CreateItemRequest request)
        {
            var item = new Item
            {
                Value = request.Value
            };
            try
            {
                _db.Items.Add(item);
                _db.SaveChanges();
                var itemDTO = new ItemDTO
                {
                    Id = item.Id,
                    Value = item.Value
                };
                return CreatedAtAction(nameof(GetItem), new { id = item.Id }, itemDTO);
            }
            catch (Exception)
            {
                return StatusCode(400);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult DeleteItem(int id)
        {
            var item = _db.Items.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            try
            {
                _db.Items.Remove(item);
                return NoContent();
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}
